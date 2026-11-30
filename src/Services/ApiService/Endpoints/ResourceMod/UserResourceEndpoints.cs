using ResourceMod.Managers;
using ResourceMod.Models.UserResourceDtos;
using Perigon.AspNetCore.Models;
using Share.Implement;

namespace ApiService.Endpoints.ResourceMod;

/// <summary>用户资源提交与审核 Minimal API endpoints.</summary>
public sealed class UserResourceEndpoints : RestEndpointBase
{
    public static void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = MapGroup(endpoints, "/api/UserResource", "UserResource", WebConst.User);
        group.MapGet("mine", MineAsync);
        group.MapGet("review", ReviewAsync).RequireAuthorization(WebConst.AdminUser);
        group.MapGet("{id:guid}", DetailAsync);
        group.MapPost("", AddAsync);
        group.MapPatch("{id:guid}", UpdateAsync);
        group.MapDelete("{id:guid}", DeleteAsync);
        group.MapPost("{id:guid}/approve", ApproveAsync).RequireAuthorization(WebConst.AdminUser);
        group.MapPost("{id:guid}/reject", RejectAsync).RequireAuthorization(WebConst.AdminUser);
    }

    /// <summary>查询当前用户提交的资源。</summary>
    public static Task<PageList<UserResourceItemDto>> MineAsync(
        [AsParameters] UserResourceFilterDto filter,
        UserResourceManager manager)
    {
        return manager.MineAsync(filter);
    }

    /// <summary>查询待审核的用户资源。</summary>
    public static Task<PageList<UserResourceItemDto>> ReviewAsync(
        [AsParameters] UserResourceFilterDto filter,
        UserResourceManager manager)
    {
        return manager.ReviewListAsync(filter);
    }

    /// <summary>获取用户资源详情。</summary>
    public static Task<UserResourceDetailDto?> DetailAsync(Guid id, UserResourceManager manager)
    {
        return manager.GetAsync(id);
    }

    /// <summary>提交用户资源。</summary>
    public static async Task<ApiResult<UserResourceCreatedDto>> AddAsync(
        UserResourceAddDto input,
        UserResourceManager manager)
    {
        var resource = await manager.AddAsync(input);
        return TypedResults.Created(
            $"/api/UserResource/{resource.Id}",
            UserResourceCreatedDto.FromEntity(resource));
    }

    /// <summary>更新用户资源。</summary>
    public static Task<bool> UpdateAsync(
        Guid id,
        UserResourceUpdateDto input,
        UserResourceManager manager)
    {
        return manager.UpdateAsync(id, input);
    }

    /// <summary>删除用户资源。</summary>
    public static Task<bool> DeleteAsync(Guid id, UserResourceManager manager)
    {
        return manager.DeleteAsync(id);
    }

    /// <summary>审核通过用户资源。</summary>
    public static Task<bool> ApproveAsync(
        Guid id,
        UserResourceReviewDto input,
        UserResourceManager manager)
    {
        return manager.ApproveAsync(id, input);
    }

    /// <summary>驳回用户资源。</summary>
    public static Task<bool> RejectAsync(
        Guid id,
        UserResourceRejectDto input,
        UserResourceManager manager)
    {
        return manager.RejectAsync(id, input);
    }
}
