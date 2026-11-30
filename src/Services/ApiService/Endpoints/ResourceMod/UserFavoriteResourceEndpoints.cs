using ResourceMod.Managers;
using ResourceMod.Models.UserFavoriteResourceDtos;
using Perigon.AspNetCore.Models;
using Share.Implement;

namespace ApiService.Endpoints.ResourceMod;

/// <summary>用户收藏资源 Minimal API endpoints.</summary>
public sealed class UserFavoriteResourceEndpoints : RestEndpointBase
{
    public static void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = MapGroup(endpoints, "/api/UserFavoriteResource", "UserFavoriteResource", WebConst.User);
        group.MapGet("mine", MineAsync);
        group.MapGet("{resourceId:guid}", DetailAsync);
        group.MapPost("", AddAsync);
        group.MapDelete("{resourceId:guid}", RemoveAsync);
    }

    /// <summary>查询当前用户收藏的资源。</summary>
    public static Task<PageList<UserFavoriteResourceItemDto>> MineAsync(
        [AsParameters] UserFavoriteResourceFilterDto filter,
        UserFavoriteResourceManager manager)
    {
        return manager.MineAsync(filter);
    }

    /// <summary>获取当前用户对资源的收藏详情。</summary>
    public static Task<UserFavoriteResourceDetailDto> DetailAsync(
        Guid resourceId,
        UserFavoriteResourceManager manager)
    {
        return manager.GetAsync(resourceId);
    }

    /// <summary>收藏资源。</summary>
    public static async Task<ApiResult<UserFavoriteResourceCreatedDto>> AddAsync(
        UserFavoriteResourceAddDto input,
        UserFavoriteResourceManager manager)
    {
        var favorite = await manager.AddAsync(input);
        return TypedResults.Created(
            $"/api/UserFavoriteResource/{favorite.ResourceId}",
            UserFavoriteResourceCreatedDto.FromEntity(favorite));
    }

    /// <summary>取消收藏资源。</summary>
    public static Task<bool> RemoveAsync(Guid resourceId, UserFavoriteResourceManager manager)
    {
        return manager.RemoveAsync(resourceId);
    }
}
