using AuditMod.Managers;
using AuditMod.Models.AuditRecordDtos;
using Perigon.AspNetCore.Models;
using Share.Implement;

namespace ApiService.Endpoints;

/// <summary>审核记录管理端点。</summary>
public sealed class AdminAuditRecordEndpoints : RestEndpointBase
{
    public static void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = MapGroup(endpoints, "/api/admin/audit-records", "AuditRecord", WebConst.AdminUser)
            .RequireAuthorization(WebConst.User);
        group.MapGet("", AllAsync);
    }

    /// <summary>查询全部审核记录。</summary>
    public static Task<PageList<AuditRecordItemDto>> AllAsync(
        [AsParameters] AuditRecordFilterDto filter,
        AuditRecordManager manager,
        CancellationToken cancellationToken)
    {
        return manager.FilterAllAsync(filter, cancellationToken);
    }
}
