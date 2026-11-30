using Share;

namespace AuditMod.Managers;

public sealed class AuditSubmissionManager(
    AppDbFactory dbContextFactory,
    IUserContext userContext,
    ILogger<AuditSubmissionManager> logger)
    : ManagerBase<DefaultDbContext, AuditRecord>(dbContextFactory, userContext, logger)
{
    public async Task<IReadOnlySet<Guid>> GetAuditorIdsAsync(string sceneCode, CancellationToken cancellationToken = default)
    {
        string normalizedSceneCode = sceneCode.Trim();
        var flow = await _dbContext.AuditFlows.SingleOrDefaultAsync(
            x => x.SceneCode == normalizedSceneCode && x.IsEnabled, cancellationToken);
        if (flow is null)
        {
            return new HashSet<Guid>();
        }

        var definitions = await _dbContext.AuditStepDefinitions.Where(x => x.FlowId == flow.Id).ToListAsync(cancellationToken);
        return definitions.SelectMany(x => x.AuditorUserIds).ToHashSet();
    }

    public async Task<AuditRecord> SubmitAsync(
        string sceneCode,
        string bizId,
        string applyReason,
        string? formSnapshotJson,
        IReadOnlyDictionary<Guid, string> auditorNames,
        Func<DefaultDbContext, AuditNotificationMessage, CancellationToken, Task> publishNotification,
        CancellationToken cancellationToken = default)
    {
        sceneCode = sceneCode.Trim();
        bizId = bizId.Trim();
        applyReason = applyReason.Trim();
        if (sceneCode.Length == 0 || bizId.Length == 0 || applyReason.Length == 0)
        {
            throw new BusinessException(Localizer.Audit_SubmissionFieldsRequired, StatusCodes.Status400BadRequest);
        }

        if (sceneCode.Length > 100 || bizId.Length > 200 || applyReason.Length > 2000)
        {
            throw new BusinessException(Localizer.Audit_SubmissionFieldsTooLong, StatusCodes.Status400BadRequest);
        }

        if (await _dbSet.AnyAsync(x => x.ApplicantUserId == _userContext.UserId && x.SceneCode == sceneCode && x.BizId == bizId && x.Status == AuditRecordStatus.InProgress, cancellationToken))
        {
            throw new BusinessException(Localizer.Audit_SubmissionExists, StatusCodes.Status409Conflict);
        }

        var flow = await _dbContext.AuditFlows.SingleOrDefaultAsync(x => x.SceneCode == sceneCode && x.IsEnabled, cancellationToken) ?? throw new BusinessException(Localizer.Audit_EnabledFlowNotFound, StatusCodes.Status400BadRequest);
        var definitions = await _dbContext.AuditStepDefinitions.Where(x => x.FlowId == flow.Id).OrderBy(x => x.StepNo).ToListAsync(cancellationToken);
        Validate(definitions);
        var ids = definitions.SelectMany(x => x.AuditorUserIds).Distinct().ToArray();
        if (ids.Any(id => !auditorNames.ContainsKey(id)))
        {
            throw new BusinessException(Localizer.Audit_AuditorNotFound, StatusCodes.Status400BadRequest);
        }

        var record = new AuditRecord { FlowId = flow.Id, FlowNameSnapshot = flow.Name, SceneCode = sceneCode, BizId = bizId, ApplicantUserId = _userContext.UserId, ApplicantNameSnapshot = _userContext.UserName ?? _userContext.UserId.ToString(), ApplyReason = applyReason, FormSnapshotJson = formSnapshotJson, CurrentStepNo = definitions[0].StepNo };
        await ExecuteInTransactionAsync(async () =>
        {
            await _dbContext.AuditRecords.InsertAsync(record, cancellationToken: cancellationToken);
            var details = new List<AuditRecordDetail>();
            var tasks = new List<AuditTask>();
            for (var i = 0; i < definitions.Count; i++)
            {
                var definition = definitions[i];
                var detail = new AuditRecordDetail { AuditRecordId = record.Id, StepDefinitionId = definition.Id, StepNoSnapshot = definition.StepNo, StepNameSnapshot = definition.Name, AuditModeSnapshot = definition.AuditMode, Status = i == 0 ? AuditStepStatus.Pending : AuditStepStatus.Waiting, StartedTime = i == 0 ? DateTimeOffset.UtcNow : null };
                details.Add(detail);
                foreach (var userId in definition.AuditorUserIds)
                {
                    tasks.Add(new AuditTask { AuditRecordDetailId = detail.Id, AssigneeUserId = userId, AssigneeNameSnapshot = auditorNames[userId], Status = i == 0 ? AuditTaskStatus.Pending : AuditTaskStatus.Waiting });
                }
            }
            await _dbContext.AuditRecordDetails.BulkInsertAsync(details, cancellationToken: cancellationToken);
            await _dbContext.AuditTasks.BulkInsertAsync(tasks, cancellationToken: cancellationToken);
            await publishNotification(
                _dbContext,
                new AuditNotificationMessage(
                    "audit-task",
                    "新的审核待办",
                    $"您有一条待审核申请：{record.FlowNameSnapshot}",
                    $"/api/audit-records/{record.Id}",
                    record.ApplicantUserId,
                    definitions[0].AuditorUserIds),
                cancellationToken);
        }, cancellationToken);
        return record;
    }
    public override Task<bool> HasPermissionAsync(Guid id)
    {
        return _dbSet.AnyAsync(x => x.Id == id && x.ApplicantUserId == _userContext.UserId);
    }
    private static void Validate(IReadOnlyList<AuditStepDefinition> definitions)
    {
        if (definitions.Count == 0 || !definitions.Select(x => x.StepNo).SequenceEqual(Enumerable.Range(1, definitions.Count)) || definitions.Any(x => x.AuditorUserIds.Length == 0 || x.AuditorUserIds.Distinct().Count() != x.AuditorUserIds.Length || !Enum.IsDefined(x.AuditMode)))
        {
            throw new BusinessException(Localizer.Audit_StepInvalid, StatusCodes.Status400BadRequest);
        }
    }

}

