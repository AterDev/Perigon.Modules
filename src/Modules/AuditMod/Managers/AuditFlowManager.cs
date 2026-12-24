using Share;

namespace AuditMod.Managers;

public sealed class AuditFlowManager(
    AppDbFactory dbContextFactory,
    IUserContext userContext,
    ILogger<AuditFlowManager> logger)
    : ManagerBase<DefaultDbContext, AuditFlow>(dbContextFactory, userContext, logger)
{
    public async Task<PageList<AuditFlowItemDto>> FilterAsync(AuditFlowFilterDto filter, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(filter);
        if (!string.IsNullOrWhiteSpace(filter.SceneCode))
        {
            Queryable = Queryable.Where(x => x.SceneCode == filter.SceneCode!.Trim());
        }

        if (!string.IsNullOrWhiteSpace(filter.Keyword))
        {
            var keyword = filter.Keyword!.Trim();
            Queryable = Queryable.Where(x => x.FlowKey.Contains(keyword) || x.Name.Contains(keyword));
        }
        if (filter.IsEnabled.HasValue)
        {
            Queryable = Queryable.Where(x => x.IsEnabled == filter.IsEnabled.Value);
        }

        return await PageListAsync<AuditFlowFilterDto, AuditFlowItemDto>(filter, MapItem, cancellationToken);
    }

    public async Task<AuditFlowDetailDto?> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var flow = await _dbContext.AuditFlows.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (flow is null)
        {
            return null;
        }

        var steps = (await _dbContext.AuditStepDefinitions.Where(x => x.FlowId == id).OrderBy(x => x.StepNo)
            .ToListAsync(cancellationToken)).Select(ToDto).ToList();
        return ToDetail(flow, steps);
    }

    public async Task<AuditFlowDetailDto> AddAsync(AuditFlowAddDto dto, IReadOnlySet<Guid> availableUserIds, CancellationToken cancellationToken = default)
    {
        var normalized = Normalize(dto);
        if (await _dbContext.AuditFlows.AnyAsync(x => x.FlowKey == normalized.FlowKey, cancellationToken))
        {
            throw new BusinessException(Localizer.Audit_FlowKeyExists, StatusCodes.Status409Conflict);
        }

        EnsureAuditorsExist(normalized.Steps, availableUserIds);
        if (normalized.IsEnabled)
        {
            await EnsureUniqueSceneAsync(normalized.SceneCode, null, cancellationToken);
        }

        var flow = new AuditFlow
        {
            FlowKey = normalized.FlowKey,
            SceneCode = normalized.SceneCode,
            Name = normalized.Name,
            IsEnabled = normalized.IsEnabled
        };
        var steps = CreateSteps(flow.Id, normalized.Steps);
        await ExecuteInTransactionAsync(async () =>
        {
            await _dbContext.AuditFlows.InsertAsync(flow, cancellationToken: cancellationToken);
            await _dbContext.AuditStepDefinitions.BulkInsertAsync(steps, cancellationToken: cancellationToken);
        }, cancellationToken);
        return ToDetail(flow, steps.OrderBy(x => x.StepNo).Select(ToDto).ToList());
    }

    public async Task<AuditFlowDetailDto> UpdateAsync(Guid id, AuditFlowUpdateDto dto, IReadOnlySet<Guid> availableUserIds, CancellationToken cancellationToken = default)
    {
        var normalized = Normalize(dto);
        var flow = await _dbContext.AuditFlows.FirstOrDefaultAsync(x => x.Id == id, cancellationToken) ?? throw new BusinessException(Localizer.Audit_FlowNotFound, StatusCodes.Status404NotFound);
        if (await _dbContext.AuditFlows.AnyAsync(x => x.Id != id && x.FlowKey == normalized.FlowKey, cancellationToken))
        {
            throw new BusinessException(Localizer.Audit_FlowKeyExists, StatusCodes.Status409Conflict);
        }

        EnsureAuditorsExist(normalized.Steps, availableUserIds);
        if (normalized.IsEnabled)
        {
            await EnsureUniqueSceneAsync(normalized.SceneCode, id, cancellationToken);
        }

        var steps = CreateSteps(id, normalized.Steps);
        var now = DateTimeOffset.UtcNow;
        await ExecuteInTransactionAsync(async () =>
        {
            await _dbContext.AuditStepDefinitions
                .Where(x => x.FlowId == id)
                .ExecuteUpdateAsync(s => s
                    .Set(x => x.IsDeleted, true)
                    .Set(x => x.UpdatedTime, now), cancellationToken: cancellationToken);
            var updated = await _dbContext.AuditFlows
                .Where(x => x.Id == id)
                .ExecuteUpdateAsync(s => s
                    .Set(x => x.FlowKey, normalized.FlowKey)
                    .Set(x => x.SceneCode, normalized.SceneCode)
                    .Set(x => x.Name, normalized.Name)
                    .Set(x => x.IsEnabled, normalized.IsEnabled)
                    .Set(x => x.UpdatedTime, now), cancellationToken: cancellationToken);
            if (updated == 0)
            {
                throw new BusinessException(Localizer.Audit_FlowNotFound, StatusCodes.Status404NotFound);
            }

            await _dbContext.AuditStepDefinitions.BulkInsertAsync(steps, cancellationToken: cancellationToken);
        }, cancellationToken);

        flow.FlowKey = normalized.FlowKey;
        flow.SceneCode = normalized.SceneCode;
        flow.Name = normalized.Name;
        flow.IsEnabled = normalized.IsEnabled;
        flow.UpdatedTime = now;
        return ToDetail(flow, steps.Select(ToDto).ToList());
    }

    public async Task SetEnabledAsync(Guid id, AuditFlowEnabledUpdateDto dto, CancellationToken cancellationToken = default)
    {
        var flow = await _dbContext.AuditFlows.FirstOrDefaultAsync(x => x.Id == id, cancellationToken) ?? throw new BusinessException(Localizer.Audit_FlowNotFound, StatusCodes.Status404NotFound);
        if (dto.Enabled)
        {
            await EnsureUniqueSceneAsync(flow.SceneCode, id, cancellationToken);
        }

        await _dbContext.AuditFlows.Where(x => x.Id == id).ExecuteUpdateAsync(s => s.Set(x => x.IsEnabled, dto.Enabled).Set(x => x.UpdatedTime, DateTimeOffset.UtcNow), cancellationToken: cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var flow = await _dbContext.AuditFlows.FirstOrDefaultAsync(x => x.Id == id, cancellationToken) ?? throw new BusinessException(Localizer.Audit_FlowNotFound, StatusCodes.Status404NotFound);
        var now = DateTimeOffset.UtcNow;
        await ExecuteInTransactionAsync(async () =>
        {
            await _dbContext.AuditStepDefinitions.Where(x => x.FlowId == id).ExecuteUpdateAsync(s => s.Set(x => x.IsDeleted, true).Set(x => x.UpdatedTime, now), cancellationToken: cancellationToken);
            await _dbContext.AuditFlows.Where(x => x.Id == id).ExecuteUpdateAsync(s => s.Set(x => x.IsDeleted, true).Set(x => x.IsEnabled, false).Set(x => x.UpdatedTime, now), cancellationToken: cancellationToken);
        }, cancellationToken);
    }

    public override Task<bool> HasPermissionAsync(Guid id)
    {
        return _dbSet.AnyAsync(x => x.Id == id);
    }

    private async Task EnsureUniqueSceneAsync(string scene, Guid? exclude, CancellationToken ct)
    {
        IQueryable<AuditFlow> query = _dbContext.AuditFlows.Where(x => x.SceneCode == scene && x.IsEnabled);
        if (exclude is Guid excludedId)
        {
            query = query.Where(x => x.Id != excludedId);
        }

        if (await query.AnyAsync(ct))
        {
            throw new BusinessException(Localizer.Audit_SceneFlowConflict, StatusCodes.Status409Conflict);
        }
    }
    private static Normalized Normalize(AuditFlowAddDto dto)
    {
        var flowKey = dto.FlowKey.Trim();
        var scene = dto.SceneCode.Trim();
        var name = dto.Name.Trim();
        if (flowKey.Length == 0 || scene.Length == 0 || name.Length == 0)
        {
            throw new BusinessException(Localizer.Audit_FlowFieldsRequired, StatusCodes.Status400BadRequest);
        }

        if (flowKey.Length > 100 || scene.Length > 100 || name.Length > 200)
        {
            throw new BusinessException(Localizer.Audit_FlowFieldsTooLong, StatusCodes.Status400BadRequest);
        }

        if (dto.Steps is null || dto.Steps.Count == 0)
        {
            throw new BusinessException(Localizer.Audit_FlowStepRequired, StatusCodes.Status400BadRequest);
        }

        var steps = dto.Steps.OrderBy(x => x.StepNo).Select((x, i) =>
        {
            var n = x.Name.Trim();
            var ids = x.AuditorUserIds ?? [];
            if (x.StepNo != i + 1 || n.Length == 0 || n.Length > 200 || ids.Count == 0 || ids.Any(Guid.Empty.Equals) || ids.Distinct().Count() != ids.Count || !Enum.IsDefined(x.AuditMode))
            {
                throw new BusinessException(Localizer.Audit_StepInvalid, StatusCodes.Status400BadRequest);
            }

            return new NormalizedStep(x.StepNo, n, ids, x.AuditMode);
        }).ToList();
        return new(flowKey, scene, name, dto.IsEnabled, steps);
    }
    private static void EnsureAuditorsExist(IReadOnlyList<NormalizedStep> steps, IReadOnlySet<Guid> availableUserIds)
    {
        var ids = steps.SelectMany(step => step.UserIds).Distinct().ToArray();
        if (ids.Any(id => !availableUserIds.Contains(id)))
        {
            throw new BusinessException(Localizer.Audit_AuditorTenantMismatch, StatusCodes.Status400BadRequest);
        }
    }
    private static List<AuditStepDefinition> CreateSteps(Guid flowId, IEnumerable<NormalizedStep> steps)
    {
        return steps.Select(x => new AuditStepDefinition
        {
            FlowId = flowId,
            StepNo = x.StepNo,
            Name = x.Name,
            AuditorUserIds = [.. x.UserIds],
            AuditMode = x.Mode
        }).ToList();
    }

    private static AuditFlowItemDto MapItem(AuditFlow x)
    {
        return AuditFlowItemDto.FromEntity(x);
    }

    private static AuditFlowDetailDto ToDetail(AuditFlow x, List<AuditFlowStepDto> steps)
    {
        return AuditFlowDetailDto.FromEntity(x, steps);
    }

    private static AuditFlowStepDto ToDto(AuditStepDefinition x)
    {
        return AuditFlowStepDto.FromEntity(x);
    }
    private sealed record Normalized(string FlowKey, string SceneCode, string Name, bool IsEnabled, List<NormalizedStep> Steps);
    private sealed record NormalizedStep(int StepNo, string Name, List<Guid> UserIds, AuditMode Mode);
}

