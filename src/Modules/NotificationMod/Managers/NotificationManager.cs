using Share;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.RegularExpressions;
using NotificationMod.Models.NotificationEventDtos;
using NotificationMod.Models.InAppNotificationDtos;
using NotificationMod.Models.NotificationReceiverDtos;
using NotificationMod.Models.NotificationRuleDtos;
using NotificationMod.Models.NotificationSourceDtos;
using NotificationMod.Models.NotificationDeliveryDtos;
using Perigon.PostgreSQL.Update;

namespace NotificationMod.Managers;

/// <summary>
/// Notification business operations. Configuration and event data are single database;
/// recipient rows are materialized at publish time so each user has an independent read state.
/// </summary>
public sealed class NotificationManager(
    AppDbFactory dbContextFactory,
    IUserContext userContext,
    ILogger<NotificationManager> logger,
    IDataProtectionProvider protectionProvider
) : ManagerBase<DefaultDbContext, InAppNotification>(dbContextFactory, userContext, logger)
{
    private readonly IDataProtector _protector = protectionProvider.CreateProtector("Perigon.NotificationMod.Secrets.v1");
    private static readonly string[] EventTypes = ["pipeline", "push", "tag_push", "merge_request", "event", "notification"];

    private DbSet<T> Set<
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] T>()
        where T : class, IEntityBase
    {
        return _dbContext.Set<T>();
    }

    public override Task<bool> HasPermissionAsync(Guid id)
    {
        return _dbSet.Where(x => x.Id == id).AnyAsync();
    }

    public async Task PublishInTransactionAsync(
        DefaultDbContext context,
        InAppNotificationPublishDto message,
        CancellationToken cancellationToken)
    {
        InAppNotification notification = message.ToEntity();
        await context.InAppNotifications.InsertAsync(notification, cancellationToken: cancellationToken);
        await context.InAppNotificationRecipients.BulkInsertAsync(
            message.RecipientIds.Select(userId => new InAppNotificationRecipient
            {
                NotificationId = notification.Id,
                UserId = userId,
            }),
            cancellationToken: cancellationToken);
    }

    public async Task<PageList<InAppNotificationItemDto>> FilterAsync(InAppNotificationFilterDto filter, bool mine = false)
    {
        IQueryable<InAppNotification> notifications = _dbSet;
        IQueryable<InAppNotificationRecipient> recipients = Set<InAppNotificationRecipient>();
        if (mine)
        {
            var userId = _userContext.UserId;
            var now = DateTimeOffset.UtcNow;
            notifications = notifications.Where(item => item.IsPublished &&
                (!item.ExpiresTime.HasValue || item.ExpiresTime > now) &&
                recipients.Any(row => row.NotificationId == item.Id && row.UserId == userId));
        }
        if (!string.IsNullOrWhiteSpace(filter.Type))
        {
            notifications = notifications.Where(x => x.Type == filter.Type);
        }

        if (!string.IsNullOrWhiteSpace(filter.Title))
        {
            notifications = notifications.Where(x => x.Title.Contains(filter.Title!));
        }

        if (filter.Published.HasValue)
        {
            notifications = notifications.Where(x => x.IsPublished == filter.Published.Value);
        }

        int count = await notifications.CountAsync();
        List<InAppNotification> rows = await notifications.OrderByDescending(x => x.CreatedTime)
            .Skip((filter.PageIndex.GetValueOrDefault(1) - 1) * filter.PageSize.GetValueOrDefault(20)).Take(filter.PageSize.GetValueOrDefault(20)).ToListAsync();
        Dictionary<Guid, bool> read = [];
        if (mine && rows.Count > 0)
        {
            Guid[] ids = rows.Select(x => x.Id).ToArray();
            read = (await recipients.Where(x => ids.Contains(x.NotificationId) && x.UserId == _userContext.UserId)
                .ToListAsync()).ToDictionary(x => x.NotificationId, x => x.IsRead);
        }
        return new PageList<InAppNotificationItemDto>
        {
            Count = count,
            PageIndex = filter.PageIndex.GetValueOrDefault(1),
            Data = rows.Select(x => ToItem(x, read.GetValueOrDefault(x.Id))).ToList()
        };
    }

    public async Task<InAppNotificationDetailDto?> GetAsync(Guid id)
    {
        InAppNotification? row = await _dbSet.Where(x => x.Id == id).FirstOrDefaultAsync();
        return row is null ? null : InAppNotificationDetailDto.FromEntity(row);
    }

    public async Task<InAppNotificationDetailDto> AddAsync(
        InAppNotificationAddDto dto,
        IReadOnlyCollection<Guid> recipientIds)
    {
        ValidateContent(dto.Type, dto.Title, dto.Content, dto.Link, dto.ExpiresTime);
        InAppNotification row = dto.ToEntity();
        row.CreatedBy = _userContext.UserId;
        await InsertAsync(row);
        if (dto.Publish)
        {
            await PublishAsync(row.Id, row.TargetUserIds, recipientIds);
        }

        return (await GetAsync(row.Id))!;
    }

    public async Task<bool> UpdateAsync(Guid id, InAppNotificationUpdateDto dto)
    {
        InAppNotification row = await _dbSet.Where(x => x.Id == id).FirstOrDefaultAsync()
            ?? throw NotFound(Localizer.Notification_NotFound);
        if (row.IsPublished)
        {
            throw new BusinessException(Localizer.Notification_PublishedCannotUpdate, StatusCodes.Status409Conflict);
        }

        dto.ToEntity(row);
        DateTimeOffset now = DateTimeOffset.UtcNow;
        ValidateContent(row.Type, row.Title, row.Content, row.Link, row.ExpiresTime);
        int updated = await _dbSet.Where(x => x.Id == id && !x.IsPublished).ExecuteUpdateAsync(set => set
            .Set(x => x.Type, row.Type).Set(x => x.Title, row.Title).Set(x => x.Content, row.Content)
            .Set(x => x.Link, row.Link).Set(x => x.ExpiresTime, row.ExpiresTime)
            .Set(x => x.TargetUserIds, row.TargetUserIds).Set(x => x.UpdatedTime, now));
        if (updated == 0)
        {
            throw new BusinessException(Localizer.Notification_AlreadyPublishedOrDeleted, StatusCodes.Status409Conflict);
        }
        return true;
    }

    public async Task<Guid[]?> GetUnpublishedTargetIdsAsync(Guid id)
    {
        InAppNotification row = await _dbSet.Where(x => x.Id == id).FirstOrDefaultAsync()
            ?? throw NotFound(Localizer.Notification_NotFound);
        return row.IsPublished ? null : row.TargetUserIds.Distinct().ToArray();
    }

    public async Task PublishAsync(
        Guid id,
        Guid[] requestedUserIds,
        IReadOnlyCollection<Guid> recipientIds)
    {
        await ExecuteInTransactionAsync(async () =>
        {
            DateTimeOffset now = DateTimeOffset.UtcNow;
            int claimed = await _dbSet.Where(x => x.Id == id && !x.IsPublished).ExecuteUpdateAsync(set => set
                .Set(x => x.IsPublished, true)
                .Set(x => x.PublishedTime, now)
                .Set(x => x.UpdatedTime, now));
            if (claimed == 0)
            {
                return;
            }

            InAppNotification published = await _dbSet.Where(x => x.Id == id).FirstOrDefaultAsync()
                ?? throw NotFound(Localizer.Notification_NotFound);
            if (!published.TargetUserIds.ToHashSet().SetEquals(requestedUserIds))
            {
                throw new BusinessException(Localizer.Notification_TargetUsersChanged, StatusCodes.Status409Conflict);
            }

            if (requestedUserIds.Length > 0 && !recipientIds.ToHashSet().SetEquals(requestedUserIds))
            {
                throw new BusinessException(Localizer.Notification_RecipientNotFound, StatusCodes.Status400BadRequest);
            }

            List<InAppNotificationRecipient> existingRows = await Set<InAppNotificationRecipient>()
                .Where(x => x.NotificationId == id).ToListAsync();
            HashSet<Guid> existing = existingRows.Select(x => x.UserId).ToHashSet();
            List<InAppNotificationRecipient> added = recipientIds.Distinct().Where(userId => !existing.Contains(userId))
                .Select(userId => new InAppNotificationRecipient
                {

                    NotificationId = id,
                    UserId = userId,
                }).ToList();
            if (added.Count > 0)
            {
                await Set<InAppNotificationRecipient>().BulkInsertAsync(added);
            }
        });
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        InAppNotification? row = await _dbSet.Where(x => x.Id == id && !x.IsPublished).FirstOrDefaultAsync();
        if (row is null)
        {
            throw NotFound(Localizer.Notification_NotFound);
        }

        await _dbSet.Where(x => x.Id == id).ExecuteUpdateAsync(set => set.Set(x => x.IsDeleted, true));
        return true;
    }

    public Task<PageList<InAppNotificationItemDto>> MineAsync(InAppNotificationFilterDto filter)
    {
        return FilterAsync(filter, true);
    }

    public async Task<InAppNotificationDetailDto> MineDetailAsync(Guid id)
    {
        DateTimeOffset now = DateTimeOffset.UtcNow;
        IQueryable<InAppNotificationRecipient> recipients = Set<InAppNotificationRecipient>();
        InAppNotification row = await _dbSet.Where(x => x.Id == id && x.IsPublished &&
            (!x.ExpiresTime.HasValue || x.ExpiresTime > now) &&
            recipients.Any(r => r.NotificationId == x.Id && r.UserId == _userContext.UserId))
            .FirstOrDefaultAsync() ?? throw NotFound(Localizer.Notification_NotFound);
        InAppNotificationRecipient recipient = await Set<InAppNotificationRecipient>()
            .Where(x => x.NotificationId == id && x.UserId == _userContext.UserId).FirstOrDefaultAsync()
            ?? throw NotFound(Localizer.Notification_NotFound);
        InAppNotificationDetailDto result = ToDetail(row, recipient.IsRead);
        result.TargetUserIds = [];
        return result;
    }

    public async Task<int> UnreadCountAsync()
    {
        DateTimeOffset now = DateTimeOffset.UtcNow;
        return await Set<InAppNotificationRecipient>().Where(x => x.UserId == _userContext.UserId && !x.IsRead &&
            _dbSet.Any(n => n.Id == x.NotificationId && n.IsPublished &&
                (!n.ExpiresTime.HasValue || n.ExpiresTime > now))).CountAsync();
    }

    public async Task<InAppNotificationReadDto> ReadAsync(Guid id)
    {
        DateTimeOffset now = DateTimeOffset.UtcNow;
        if (!await _dbSet.Where(x => x.Id == id && x.IsPublished && (!x.ExpiresTime.HasValue || x.ExpiresTime > now)).AnyAsync())
        {
            throw new BusinessException(Localizer.Notification_ExpiredOrNotFound, StatusCodes.Status404NotFound);
        }

        InAppNotificationRecipient? row = await Set<InAppNotificationRecipient>().Where(x => x.NotificationId == id && x.UserId == _userContext.UserId).FirstOrDefaultAsync()
            ?? throw new BusinessException(Localizer.Notification_NotAssigned, StatusCodes.Status404NotFound);
        if (!row.IsRead)
        {
            DateTimeOffset readTime = now;
            int updated = await Set<InAppNotificationRecipient>().Where(x => x.Id == row.Id && !x.IsRead)
                .ExecuteUpdateAsync(x => x.Set(y => y.IsRead, true).Set(y => y.ReadTime, readTime));
            if (updated > 0)
            {
                row.IsRead = true;
                row.ReadTime = readTime;
            }
            else
            {
                // 并发请求已标记为已读时，返回首次读取的时间。
                row = await Set<InAppNotificationRecipient>()
                    .Where(x => x.Id == row.Id)
                    .FirstOrDefaultAsync() ?? row;
            }
        }
        return InAppNotificationReadDto.FromEntity(row);
    }

    public async Task<PageList<NotificationSourceItemDto>> SourcesAsync(FilterBase filter)
    {
        var set = Set<NotificationSource>();
        int count = await set.CountAsync();
        var rows = await set.OrderByDescending(x => x.CreatedTime).Skip((filter.PageIndex.GetValueOrDefault(1) - 1) * filter.PageSize.GetValueOrDefault(20)).Take(filter.PageSize.GetValueOrDefault(20)).ToListAsync();
        return new()
        {
            Count = count,
            PageIndex = filter.PageIndex.GetValueOrDefault(1),
            Data = rows.Select(ToItem).ToList()
        };
    }
    public async Task<NotificationSourceItemDto> SaveSourceAsync(Guid? id, NotificationSourceAddDto dto)
    {
        ValidateName(dto.Name);
        ValidateSource(dto);
        NotificationSource row = id is Guid key ? await Set<NotificationSource>().Where(x => x.Id == key).FirstOrDefaultAsync() ?? throw NotFound(Localizer.Notification_SourceNotFound) : dto.ToEntity();
        dto.ToEntity(row);
        if (!string.IsNullOrWhiteSpace(dto.Secret))
        {
            row.ProtectedSecret = _protector.Protect(dto.Secret);
        }
        else if (string.IsNullOrWhiteSpace(row.ProtectedSecret))
        {
            throw new BusinessException(Localizer.Notification_SecretRequired, StatusCodes.Status400BadRequest);
        }

        if (id is null)
        {
            await Set<NotificationSource>().InsertAsync(row);
        }
        else
        {
            await Set<NotificationSource>().Where(x => x.Id == row.Id).ExecuteUpdateAsync(s => s.Set(x => x.Name, row.Name).Set(x => x.Type, row.Type).Set(x => x.Enabled, row.Enabled).Set(x => x.ProtectedSecret, row.ProtectedSecret).Set(x => x.AuthType, row.AuthType).Set(x => x.HeaderKey, row.HeaderKey));
        }

        return ToItem(row);
    }
    public async Task<bool> DeleteSourceAsync(Guid id)
    {
        if (await Set<NotificationRule>().Where(x => x.SourceId == id).AnyAsync())
        {
            throw new BusinessException(Localizer.Notification_SourceReferenced, StatusCodes.Status409Conflict);
        }

        if (await Set<NotificationSource>().Where(x => x.Id == id)
            .ExecuteUpdateAsync(set => set.Set(x => x.IsDeleted, true).Set(x => x.Enabled, false)) == 0)
        {
            throw NotFound(Localizer.Notification_SourceNotFound);
        }

        return true;
    }

    public async Task<PageList<NotificationReceiverItemDto>> ReceiversAsync(FilterBase filter)
    {
        var set = Set<NotificationReceiver>();
        int count = await set.CountAsync();
        var rows = await set.OrderByDescending(x => x.CreatedTime).Skip((filter.PageIndex.GetValueOrDefault(1) - 1) * filter.PageSize.GetValueOrDefault(20)).Take(filter.PageSize.GetValueOrDefault(20)).ToListAsync();
        return new()
        {
            Count = count,
            PageIndex = filter.PageIndex.GetValueOrDefault(1),
            Data = rows.Select(ToItem).ToList()
        };
    }
    public async Task<NotificationReceiverItemDto> SaveReceiverAsync(Guid? id, NotificationReceiverAddDto dto)
    {
        ValidateName(dto.Name);
        ValidateReceiver(dto);
        NotificationReceiver row = id is Guid key ? await Set<NotificationReceiver>().Where(x => x.Id == key).FirstOrDefaultAsync() ?? throw NotFound(Localizer.Notification_ReceiverNotFound) : dto.ToEntity();
        dto.ToEntity(row);
        if (!string.IsNullOrWhiteSpace(dto.Secret))
        {
            row.ProtectedSecret = _protector.Protect(dto.Secret);
        }
        else if (dto.AuthType.Trim().Equals("none", StringComparison.OrdinalIgnoreCase))
        {
            row.ProtectedSecret = string.Empty;
        }
        else if (string.IsNullOrWhiteSpace(row.ProtectedSecret))
        {
            throw new BusinessException(Localizer.Notification_SecretRequired, StatusCodes.Status400BadRequest);
        }


        if (id is null)
        {
            await Set<NotificationReceiver>().InsertAsync(row);
        }
        else
        {
            int affected = await Set<NotificationReceiver>().Where(x => x.Id == row.Id)
                .ExecuteUpdateAsync(set => set
                    .Set(x => x.Name, row.Name)
                    .Set(x => x.Type, row.Type)
                    .Set(x => x.Enabled, row.Enabled)
                    .Set(x => x.Endpoint, row.Endpoint)
                    .Set(x => x.HttpMethod, row.HttpMethod)
                    .Set(x => x.AuthType, row.AuthType)
                    .Set(x => x.AuthName, row.AuthName)
                    .Set(x => x.AuthScheme, row.AuthScheme)
                    .Set(x => x.ProtectedSecret, row.ProtectedSecret)
                    .Set(x => x.BodyTemplate, row.BodyTemplate)
                    .Set(x => x.TimeoutSeconds, row.TimeoutSeconds)
                    .Set(x => x.RateLimitPerMinute, row.RateLimitPerMinute)
                    .Set(x => x.SuccessField, row.SuccessField)
                    .Set(x => x.SuccessValue, row.SuccessValue));
            if (affected == 0)
            {
                throw NotFound(Localizer.Notification_ReceiverNotFound);
            }
        }

        return ToItem(row);
    }
    public async Task<bool> DeleteReceiverAsync(Guid id)
    {
        if (await Set<NotificationRuleReceiver>().Where(x => x.ReceiverId == id).AnyAsync())
        {
            throw new BusinessException(Localizer.Notification_ReceiverReferenced, StatusCodes.Status409Conflict);
        }

        if (await Set<NotificationReceiver>().Where(x => x.Id == id)
            .ExecuteUpdateAsync(set => set.Set(x => x.IsDeleted, true).Set(x => x.Enabled, false)) == 0)
        {
            throw NotFound(Localizer.Notification_ReceiverNotFound);
        }

        return true;
    }

    public async Task<PageList<NotificationRuleItemDto>> RulesAsync(FilterBase filter)
    {
        var set = Set<NotificationRule>();
        int count = await set.CountAsync();
        var rows = await set.OrderByDescending(x => x.CreatedTime).Skip((filter.PageIndex.GetValueOrDefault(1) - 1) * filter.PageSize.GetValueOrDefault(20)).Take(filter.PageSize.GetValueOrDefault(20)).ToListAsync();
        Guid[] ids = rows.Select(x => x.Id).ToArray();
        var links = ids.Length == 0
            ? []
            : await Set<NotificationRuleReceiver>().Where(x => ids.Contains(x.RuleId)).ToListAsync();
        var receiversByRule = links.ToLookup(link => link.RuleId, link => link.ReceiverId);
        return new()
        {
            Count = count,
            PageIndex = filter.PageIndex.GetValueOrDefault(1),
            Data = rows.Select(x => ToItem(x, receiversByRule[x.Id].ToArray())).ToList()
        };
    }
    public async Task<NotificationRuleItemDto> SaveRuleAsync(Guid? id, NotificationRuleAddDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name) || dto.ReceiverIds is not { Length: > 0 and <= 100 } || dto.EventTypes is not { Length: > 0 and <= 6 } || dto.EventTypes.Any(x => !EventTypes.Contains(x)) || dto.Statuses is null || dto.Statuses.Length > 3 || dto.Statuses.Any(x => x is not ("success" or "failed" or "canceled")) || dto.ProjectIds is null || dto.ProjectIds.Length > 100 || dto.ProjectIds.Any(x => x <= 0))
        {
            throw new BusinessException(Localizer.Notification_RuleInvalid, StatusCodes.Status400BadRequest);
        }

        NotificationSource source = await Set<NotificationSource>().Where(x => x.Id == dto.SourceId).FirstOrDefaultAsync() ?? throw NotFound(Localizer.Notification_SourceNotFound);
        string[] allowed = source.Type switch
        {
            "gitlab" => ["pipeline", "push", "tag_push", "merge_request"],
            "event" => ["event"],
            "notification" => ["notification"],
            _ => []
        };
        if (dto.EventTypes.Any(x => !allowed.Contains(x)))
        {
            throw new BusinessException(Localizer.Notification_EventTypeMismatch, StatusCodes.Status400BadRequest);
        }

        Guid[] receiverIds = dto.ReceiverIds.Distinct().ToArray();
        if (await Set<NotificationReceiver>().Where(x => receiverIds.Contains(x.Id)).CountAsync() != receiverIds.Length)
        {
            throw new BusinessException(Localizer.Notification_ReceiverNotFoundForRule, StatusCodes.Status400BadRequest);
        }

        NotificationRule row = id is Guid key ? await Set<NotificationRule>().Where(x => x.Id == key).FirstOrDefaultAsync() ?? throw NotFound(Localizer.Notification_RuleNotFound) : dto.ToEntity();
        dto.ToEntity(row);
        await ExecuteInTransactionAsync(async () =>
        {
            if (id is null)
            {
                await Set<NotificationRule>().InsertAsync(row);
            }
            else
            {
                await Set<NotificationRule>().Where(x => x.Id == row.Id).ExecuteUpdateAsync(s => s
                    .Set(x => x.Name, row.Name)
                    .Set(x => x.SourceId, row.SourceId)
                    .Set(x => x.Enabled, row.Enabled)
                    .Set(x => x.EventTypes, row.EventTypes)
                    .Set(x => x.Statuses, row.Statuses)
                    .Set(x => x.ProjectIds, row.ProjectIds));
            }

            await Set<NotificationRuleReceiver>().Where(x => x.RuleId == row.Id).ExecuteDeleteAsync();
            await Set<NotificationRuleReceiver>().BulkInsertAsync(
                receiverIds.Select(receiverId => new NotificationRuleReceiver
                {
                    RuleId = row.Id,
                    ReceiverId = receiverId
                }));
        });
        return ToItem(row, receiverIds);
    }
    public async Task<bool> DeleteRuleAsync(Guid id)
    {
        if (!await Set<NotificationRule>().Where(x => x.Id == id).AnyAsync())
        {
            throw NotFound(Localizer.Notification_RuleNotFound);
        }

        await ExecuteInTransactionAsync(async () =>
        {
            await Set<NotificationRuleReceiver>().Where(x => x.RuleId == id)
                .ExecuteUpdateAsync(set => set.Set(x => x.IsDeleted, true));
            await Set<NotificationRule>().Where(x => x.Id == id)
                .ExecuteUpdateAsync(set => set.Set(x => x.IsDeleted, true).Set(x => x.Enabled, false));
        });
        return true;
    }

    public async Task<PageList<NotificationEventItemDto>> EventsAsync(FilterBase filter)
    {
        var set = Set<NotificationEvent>();
        int count = await set.CountAsync();
        var rows = await set.OrderByDescending(x => x.CreatedTime).Skip((filter.PageIndex.GetValueOrDefault(1) - 1) * filter.PageSize.GetValueOrDefault(20)).Take(filter.PageSize.GetValueOrDefault(20)).ToListAsync();
        return new()
        {
            Count = count,
            PageIndex = filter.PageIndex.GetValueOrDefault(1),
            Data = rows.Select(NotificationEventItemDto.FromEntity).ToList()
        };
    }

    public async Task<PageList<NotificationDeliveryItemDto>> DeliveriesAsync(FilterBase filter)
    {
        var set = Set<NotificationDelivery>();
        int count = await set.CountAsync();
        List<NotificationDelivery> rows = await set.OrderByDescending(x => x.CreatedTime)
            .Skip((filter.PageIndex.GetValueOrDefault(1) - 1) * filter.PageSize.GetValueOrDefault(20)).Take(filter.PageSize.GetValueOrDefault(20)).ToListAsync();
        Guid[] eventIds = rows.Select(x => x.EventId).Distinct().ToArray();
        List<NotificationEvent> events = eventIds.Length == 0 ? [] : await Set<NotificationEvent>().Where(x => eventIds.Contains(x.Id)).ToListAsync();
        Dictionary<Guid, NotificationEvent> lookup = events.ToDictionary(x => x.Id);
        return new PageList<NotificationDeliveryItemDto>
        {
            Count = count,
            PageIndex = filter.PageIndex.GetValueOrDefault(1),
            Data = rows.Select(row =>
            {
                lookup.TryGetValue(row.EventId, out NotificationEvent? value);
                return NotificationDeliveryItemDto.FromEntity(row, value);
            }).ToList()
        };
    }

    private async Task<bool> DeleteSetAsync<
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] T>(
        Guid id, string name) where T : class, IEntityBase, new()
    {
        if (await Set<T>().Where(x => x.Id == id).ExecuteDeleteAsync() == 0)
        {
            throw NotFound(name);
        }

        return true;
    }
    private static InAppNotificationItemDto ToItem(InAppNotification x, bool read)
    {
        return InAppNotificationItemDto.FromEntity(x, read);
    }

    private static InAppNotificationDetailDto ToDetail(InAppNotification x, bool read)
    {
        return InAppNotificationDetailDto.FromEntity(x, read);
    }

    private static NotificationSourceItemDto ToItem(NotificationSource x)
    {
        return NotificationSourceItemDto.FromEntity(x);
    }

    private static NotificationReceiverItemDto ToItem(NotificationReceiver x)
    {
        return NotificationReceiverItemDto.FromEntity(x);
    }

    private static NotificationRuleItemDto ToItem(NotificationRule x, Guid[] receiverIds)
    {
        return NotificationRuleItemDto.FromEntity(x, receiverIds);
    }

    private static BusinessException NotFound(string name)
    {
        return new(name, StatusCodes.Status404NotFound);
    }

    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length > 100)
        {
            throw new BusinessException(Localizer.Notification_NameInvalid, 400);
        }
    }
    private static void ValidateContent(string type, string title, string content, string link, DateTimeOffset? expires)
    {
        if (type is not ("message" or "announcement") || string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(content))
        {
            throw new BusinessException(Localizer.Notification_ContentInvalid, 400);
        }

        if (!string.IsNullOrWhiteSpace(link) && (!Uri.TryCreate(link, UriKind.Absolute, out var uri) || uri.Scheme is not ("http" or "https")))
        {
            throw new BusinessException(Localizer.Notification_LinkInvalid, 400);
        }

        if (expires <= DateTimeOffset.UtcNow)
        {
            throw new BusinessException(Localizer.Notification_ExpiryInvalid, 400);
        }
    }
    private static void ValidateSource(NotificationSourceAddDto dto)
    {
        if (dto.Type is not ("gitlab" or "event" or "notification") || dto.AuthType is not ("query" or "header") || (dto.AuthType == "header" && !Regex.IsMatch(dto.HeaderKey, "^[A-Za-z0-9-]{1,100}$")))
        {
            throw new BusinessException(Localizer.Notification_SourceInvalid, 400);
        }
    }
    private static void ValidateReceiver(NotificationReceiverAddDto dto)
    {
        if (!Uri.TryCreate(dto.Endpoint, UriKind.Absolute, out var uri) || uri.Scheme is not ("http" or "https") || dto.HttpMethod is not ("POST" or "PUT") || dto.AuthType is not ("query" or "header" or "none") || dto.TimeoutSeconds is < 1 or > 30 || dto.RateLimitPerMinute is < 1 or > 600)
        {
            throw new BusinessException(Localizer.Notification_ReceiverInvalid, 400);
        }

        try
        {
            using var _ = JsonDocument.Parse(dto.BodyTemplate.Replace("{content}", "content").Replace("{title}", "title").Replace("{link}", "https://example.com"));
        }
        catch (JsonException)
        {
            throw new BusinessException(Localizer.Notification_BodyTemplateInvalid, 400);
        }
    }
}

