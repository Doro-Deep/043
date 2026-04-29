using CampusCompetitionSystem.Core.DTOs;

namespace CampusCompetitionSystem.Core.Interfaces
{
    /// <summary>
    /// 报名服务接口
    /// </summary>
    public interface IRegistrationService
    {
        #region 报名操作

        /// <summary>
        /// 提交报名申请
        /// </summary>
        /// <param name="request">报名请求</param>
        /// <param name="userId">用户ID</param>
        /// <returns>报名详情</returns>
        Task<ApiResponse<RegistrationDetailResponse>> SubmitAsync(SubmitRegistrationRequest request, int userId);

        /// <summary>
        /// 取消报名
        /// </summary>
        /// <param name="registrationId">报名记录ID</param>
        /// <param name="userId">用户ID</param>
        /// <returns>操作结果</returns>
        Task<ApiResponse<bool>> CancelAsync(int registrationId, int userId);

        #endregion

        #region 审核操作

        /// <summary>
        /// 审核报名
        /// </summary>
        /// <param name="registrationId">报名记录ID</param>
        /// <param name="request">审核请求</param>
        /// <param name="reviewerId">审核人ID</param>
        /// <returns>操作结果</returns>
        Task<ApiResponse<bool>> ReviewAsync(int registrationId, ReviewRegistrationRequest request, int reviewerId);

        /// <summary>
        /// 批量审核报名
        /// </summary>
        /// <param name="registrationIds">报名记录ID列表</param>
        /// <param name="request">审核请求</param>
        /// <param name="reviewerId">审核人ID</param>
        /// <returns>操作结果</returns>
        Task<ApiResponse<int>> BatchReviewAsync(List<int> registrationIds, ReviewRegistrationRequest request, int reviewerId);

        #endregion

        #region 查询操作

        /// <summary>
        /// 获取赛事的报名列表
        /// </summary>
        /// <param name="competitionId">赛事ID</param>
        /// <param name="query">分页查询参数</param>
        /// <param name="status">状态过滤</param>
        /// <param name="userId">操作用户ID（用于权限检查）</param>
        /// <returns>分页结果</returns>
        Task<ApiResponse<PagedResult<RegistrationListResponse>>> GetByCompetitionAsync(
            int competitionId, PagingQuery query, int? status = null, int? userId = null);

        /// <summary>
        /// 获取我的报名列表
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="query">分页查询参数</param>
        /// <param name="status">状态过滤</param>
        /// <returns>分页结果</returns>
        Task<ApiResponse<PagedResult<RegistrationListResponse>>> GetMyRegistrationsAsync(
            int userId, PagingQuery query, int? status = null);

        /// <summary>
        /// 获取报名详情
        /// </summary>
        /// <param name="registrationId">报名记录ID</param>
        /// <param name="userId">用户ID（用于权限检查）</param>
        /// <returns>报名详情</returns>
        Task<ApiResponse<RegistrationDetailResponse>> GetByIdAsync(int registrationId, int? userId = null);

        /// <summary>
        /// 检查用户是否已报名
        /// </summary>
        /// <param name="competitionId">赛事ID</param>
        /// <param name="userId">用户ID</param>
        /// <returns>是否已报名</returns>
        Task<ApiResponse<bool>> HasRegisteredAsync(int competitionId, int userId);

        #endregion

        #region 团队管理

        /// <summary>
        /// 添加团队成员
        /// </summary>
        /// <param name="registrationId">报名记录ID</param>
        /// <param name="userIds">用户ID列表</param>
        /// <param name="leaderId">队长ID</param>
        /// <returns>操作结果</returns>
        Task<ApiResponse<bool>> AddTeamMembersAsync(int registrationId, List<int> userIds, int leaderId);

        /// <summary>
        /// 移除团队成员
        /// </summary>
        /// <param name="registrationId">报名记录ID</param>
        /// <param name="teamMemberId">团队成员ID</param>
        /// <param name="leaderId">队长ID</param>
        /// <returns>操作结果</returns>
        Task<ApiResponse<bool>> RemoveTeamMemberAsync(int registrationId, int teamMemberId, int leaderId);

        #endregion
    }
}
