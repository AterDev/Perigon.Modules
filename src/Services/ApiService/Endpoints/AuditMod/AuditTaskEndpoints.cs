using AuditMod.Demands;
using AuditMod.Managers;
using AuditMod.Models.AuditTaskDtos;
using Perigon.AspNetCore.Models;
using Share;
using Share.Implement;

namespace ApiService.Endpoints;

/// <summary>审核任务业务端点。</summary>
public sealed class AuditTaskEndpoints : RestEndpointBase
{
    public static void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = MapGroup(endpoints, "/api/audit-tasks", "AuditTask", WebConst.User);
        group.MapGet("/mine", MineAsync);
        group.MapGet("/{id:guid}", GetAsync);
        group.MapPost("/{id:guid}/approve", ApproveAsync);
        group.MapPost("/{id:guid}/reject", RejectAsync);
    }

    /// <summary>查询当前用户的审核任务。</summary>
    public static Task<PageList<AuditTaskItemDto>> MineAsync(
        [AsParameters] AuditTaskFilterDto filter,
        IUserContext user,
        AuditTaskManager manager,
        CancellationToken cancellationToken)
    {
        return manager.FilterMineAsync(user.UserId, filter, cancellationToken);
    }

    /// <summary>获取审核任务详情。</summary>
    public static async Task<RestEndpointBase.ApiResult<AuditTaskDetailDto>> GetAsync(
        Guid id,
        IUserContext user,
        AuditTaskManager manager,
        CancellationToken cancellationToken)
    {
        var result = await manager.GetAsync(id, user.UserId, cancellationToken);
        return result is null ? NotFound(Localizer.Audit_NotFoundResource) : result;
    }

    /// <summary>通过审核任务。</summary>
    public static Task<AuditTaskDetailDto> ApproveAsync(
        Guid id,
        AuditDecisionDto dto,
        IUserContext user,
        AuditTaskManager manager,
        IAuditNotificationDemand notificationDemand,
        CancellationToken cancellationToken)
    {
        return manager.ApproveAsync(
            id, user.UserId, dto,
            notificationDemand.PublishAsync,
            cancellationToken);
    }

    /// <summary>驳回审核任务。</summary>
    public static Task<AuditTaskDetailDto> RejectAsync(
        Guid id,
        AuditDecisionDto dto,
        IUserContext user,
        AuditTaskManager manager,
        IAuditNotificationDemand notificationDemand,
        CancellationToken cancellationToken)
    {
        return manager.RejectAsync(
            id, user.UserId, dto,
            notificationDemand.PublishAsync,
            cancellationToken);
    }
}
