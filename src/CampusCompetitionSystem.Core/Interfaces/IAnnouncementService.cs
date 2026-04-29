using CampusCompetitionSystem.Core.DTOs;

namespace CampusCompetitionSystem.Core.Interfaces
{
    /// <summary>
    /// 公告服务接口
    /// </summary>
    public interface IAnnouncementService
    {
        #region 公告管理

        /// <summary>
        /// 创建公告
        /// </summary>
        /// <param name="request">创建请求</param>
        /// <param name="publisherId">发布人ID</param>
        /// <returns>公告详情</returns>
        Task<ApiResponse<AnnouncementDetailResponse>> CreateAsync(CreateAnnouncementRequest request, int publisherId);

        /// <summary>
        /// 更新公告
        /// </summary>
        /// <param name="announcementId">公告ID</param>
        /// <param name="request">更新请求</param>
        /// <param name="userId">操作用户ID</param>
        /// <returns>公告详情</returns>
        Task<ApiResponse<AnnouncementDetailResponse>> UpdateAsync(int announcementId, UpdateAnnouncementRequest request, int userId);

        /// <summary>
        /// 删除公告
        /// </summary>
        /// <param name="announcementId">公告ID</param>
        /// <param name="userId">操作用户ID</param>
        /// <returns>操作结果</returns>
        Task<ApiResponse<bool>> DeleteAsync(int announcementId, int userId);

        /// <summary>
        /// 发布公告
        /// </summary>
        /// <param name="announcementId">公告ID</param>
        /// <param name="userId">操作用户ID</param>
        /// <returns>操作结果</returns>
        Task<ApiResponse<bool>> PublishAsync(int announcementId, int userId);

        /// <summary>
        /// 取消发布
        /// </summary>
        /// <param name="announcementId">公告ID</param>
        /// <param name="userId">操作用户ID</param>
        /// <returns>操作结果</returns>
        Task<ApiResponse<bool>> UnpublishAsync(int announcementId, int userId);

        #endregion

        #region 公告查询

        /// <summary>
        /// 获取公告列表（分页）
        /// </summary>
        /// <param name="query">分页查询参数</param>
        /// <param name="competitionId">赛事ID过滤（可选）</param>
        /// <param name="type">类型过滤（可选）</param>
        /// <param name="onlyPublished">是否只显示已发布的</param>
        /// <returns>分页结果</returns>
        Task<ApiResponse<PagedResult<AnnouncementListResponse>>> GetListAsync(
            PagingQuery query, int? competitionId = null, int? type = null, bool onlyPublished = true);

        /// <summary>
        /// 获取赛事的公告列表
        /// </summary>
        /// <param name="competitionId">赛事ID</param>
        /// <param name="onlyPublished">是否只显示已发布的</param>
        /// <returns>公告列表</returns>
        Task<ApiResponse<List<AnnouncementListResponse>>> GetByCompetitionAsync(int competitionId, bool onlyPublished = true);

        /// <summary>
        /// 获取公告详情
        /// </summary>
        /// <param name="announcementId">公告ID</param>
        /// <param name="userId">用户ID（用于权限检查）</param>
        /// <returns>公告详情</returns>
        Task<ApiResponse<AnnouncementDetailResponse>> GetByIdAsync(int announcementId, int? userId = null);

        /// <summary>
        /// 获取置顶公告
        /// </summary>
        /// <param name="limit">返回数量</param>
        /// <returns>公告列表</returns>
        Task<ApiResponse<List<AnnouncementListResponse>>> GetTopAnnouncementsAsync(int limit = 5);

        #endregion
    }
}
