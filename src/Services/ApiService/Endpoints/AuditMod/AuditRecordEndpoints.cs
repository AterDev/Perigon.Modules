using AuditMod.Demands;
using AuditMod.Managers;
using AuditMod.Models.AuditRecordDtos;
using Perigon.AspNetCore.Models;
using Share;
using Share.Implement;

namespace ApiService.Endpoints;

/// <summary>审核记录业务端点。</summary>
public sealed class AuditRecordEndpoints : RestEndpointBase
{
    public static void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = MapGroup(endpoints, "/api/audit-records", "AuditRecord", WebConst.User);
        group.MapPost("", SubmitAsync);
        group.MapGet("/mine", MineAsync);
        group.MapGet("/{id:guid}", GetAsync);
        group.MapPost("/{id:guid}/withdraw", WithdrawAsync);
    }

    /// <summary>提交审核记录。</summary>
    public static async Task<RestEndpointBase.ApiResult<AuditRecordDetailDto>> SubmitAsync(
        AuditRecordSubmitDto dto,
        AuditSubmissionManager submission,
        AuditRecordManager manager,
        IAuditUserDemand users,
        IAuditNotificationDemand notificationDemand,
        CancellationToken cancellationToken)
    {
        var auditorIds = await submission.GetAuditorIdsAsync(dto.SceneCode, cancellationToken);
        var auditorNames = await users.GetDisplayNamesAsync(auditorIds, cancellationToken);
        var record = await submission.SubmitAsync(
            dto.SceneCode,
            dto.BizId,
            dto.ApplyReason,
            dto.FormSnapshotJson,
            auditorNames,
            notificationDemand.PublishAsync,
            cancellationToken);
        var detail = await manager.GetAsync(record.Id, cancellationToken);
        return detail is null
            ? NotFound(Localizer.Audit_NotFoundResource)
            : TypedResults.Created($"/api/audit-records/{record.Id}", detail);
    }

    /// <summary>查询当前用户的审核记录。</summary>
    public static Task<PageList<AuditRecordItemDto>> MineAsync(
        [AsParameters] AuditRecordFilterDto filter,
        AuditRecordManager manager,
        CancellationToken cancellationToken)
    {
        return manager.FilterMineAsync(filter, cancellationToken);
    }

    /// <summary>获取审核记录详情。</summary>
    public static async Task<RestEndpointBase.ApiResult<AuditRecordDetailDto>> GetAsync(
        Guid id,
        AuditRecordManager manager,
        CancellationToken cancellationToken)
    {
        var result = await manager.GetAsync(id, cancellationToken);
        return result is null ? NotFound(Localizer.Audit_NotFoundResource) : result;
    }

    /// <summary>撤回审核记录。</summary>
    public static Task<AuditRecordDetailDto> WithdrawAsync(
        Guid id,
        AuditRecordWithdrawDto dto,
        IUserContext user,
        AuditRecordManager manager,
        CancellationToken cancellationToken)
    {
        return manager.WithdrawAsync(id, user.UserId, dto, cancellationToken);
    }
}
