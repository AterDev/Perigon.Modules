using Entity.SystemMod;
using EntityFramework.AppDbFactory;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Npgsql;
using Perigon.AspNetCore.Constants;
using Perigon.PostgreSQL;
using Share.Implement;
using SystemMod.Managers;
using SystemMod.Models.SysMenuDtos;

namespace ApiTest;

public sealed class SysMenuSyncTests
{
    [Test]
    public async Task Sync_ShouldUpdateDifferentValuesInOneStatementAndSkipUnchangedMenus()
    {
        var connectionString = await GlobalHooks.App!.GetConnectionStringAsync(AppConst.Default)
            ?? throw new InvalidOperationException("Missing test database connection.");
        await GlobalHooks.NotificationService!.WaitForResourceAsync("ApiService", KnownResourceStates.Running)
            .WaitAsync(TimeSpan.FromSeconds(60));

        // 同步会删除未提交的菜单，使用独立 schema，禁止回退到公共表。
        var schema = $"menu_sync_{Guid.NewGuid():N}";
        var options = new NpgsqlConnectionStringBuilder(connectionString)
        {
            SearchPath = schema,
            Pooling = false
        };
        await using var connection = new NpgsqlConnection(options.ConnectionString);
        await connection.OpenAsync();
        await using var create = new NpgsqlCommand($"CREATE SCHEMA {schema}", connection);
        await create.ExecuteNonQueryAsync();
        try
        {
            await using var setup = new NpgsqlCommand("""
                CREATE TABLE "SysMenus" (LIKE public."SysMenus" INCLUDING DEFAULTS);
                CREATE TABLE updates (affected integer);
                CREATE FUNCTION log_update() RETURNS trigger LANGUAGE plpgsql AS $$
                BEGIN
                    INSERT INTO updates SELECT count(*) FROM changed;
                    RETURN NULL;
                END;
                $$;
                CREATE TRIGGER count_updates AFTER UPDATE ON "SysMenus"
                    REFERENCING NEW TABLE AS changed FOR EACH STATEMENT EXECUTE FUNCTION log_update();
                """, connection);
            await setup.ExecuteNonQueryAsync();

            var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
            {
                [$"ConnectionStrings:{AppConst.Default}"] = options.ConnectionString
            }).Build();
            using var manager = new SysMenuManager(
                new AppDbFactory(configuration),
                NullLogger<SysMenuManager>.Instance,
                new UserContext(new HttpContextAccessor
                {
                    HttpContext = new DefaultHttpContext()
                }));
            await using var db = AppDbFactory.CreateDbContext(options.ConnectionString);
            var first = new SysMenu
            {
                AccessCode = "first",
                Name = "First",
                Path = "/keep",
                Icon = "old",
                Hidden = false
            };
            var second = new SysMenu
            {
                AccessCode = "second",
                Name = "Second",
                ParentId = first.Id
            };
            await db.SysMenus.BulkInsertAsync([first, second]);
            List<SysMenuSyncDto> menus =
            [
                new()
                {
                    AccessCode = "second",
                    Name = "Second updated",
                    Sort = 2,
                    Icon = "star"
                },
                new()
                {
                    AccessCode = "first",
                    Name = "User's menu",
                    Sort = 7
                },
                new()
                {
                    AccessCode = "new",
                    Name = "New"
                }
            ];

            await Assert.That(await manager.SyncSysMenusAsync(menus)).IsTrue();
            await Assert.That(await manager.SyncSysMenusAsync(menus)).IsFalse();
            var rows = (await db.SysMenus.ToListAsync()).ToDictionary(menu => menu.AccessCode);
            await Assert.That(rows.Count).IsEqualTo(3);
            await Assert.That(rows["first"].Name).IsEqualTo("User's menu");
            await Assert.That(rows["first"].Sort).IsEqualTo(7);
            await Assert.That(rows["first"].Icon).IsNull();
            await Assert.That(rows["first"].Path).IsEqualTo("/keep");
            await Assert.That(rows["first"].Hidden).IsFalse();
            await Assert.That(rows["second"].Name).IsEqualTo("Second updated");
            await Assert.That(rows["second"].Sort).IsEqualTo(2);
            await Assert.That(rows["second"].Icon).IsEqualTo("star");
            await Assert.That(rows["second"].ParentId).IsEqualTo(first.Id);

            await using var counts = new NpgsqlCommand("SELECT affected FROM updates", connection);
            await using var reader = await counts.ExecuteReaderAsync();
            await Assert.That(await reader.ReadAsync()).IsTrue();
            await Assert.That(reader.GetInt32(0)).IsEqualTo(2);
            await Assert.That(await reader.ReadAsync()).IsFalse();
        }
        finally
        {
            await using var cleanup = new NpgsqlCommand($"DROP SCHEMA {schema} CASCADE", connection);
            await cleanup.ExecuteNonQueryAsync();
        }
    }
}
