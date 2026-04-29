using CampusCompetitionSystem.Core.DTOs;

namespace CampusCompetitionSystem.Core.Interfaces
{
    /// <summary>
    /// 赛事服务接口
    /// </summary>
    public interface ICompetitionService
    {
        #region 赛事管理

        /// <summary>
        /// 创建赛事
        /// </summary>
        /// <param name="request">创建请求</param>
        /// <param name="organizerId">组织者ID</param>
        /// <returns>赛事详情</returns>
        Task<ApiResponse<CompetitionDetailResponse>> CreateAsync(CreateCompetitionRequest request, int organizerId);

        /// <summary>
        /// 更新赛事
        /// </summary>
        /// <param name="competitionId">赛事ID</param>
        /// <param name="request">更新请求</param>
        /// <param name="userId">操作用户ID</param>
        /// <returns>赛事详情</returns>
        Task<ApiResponse<CompetitionDetailResponse>> UpdateAsync(int competitionId, UpdateCompetitionRequest request, int userId);

        /// <summary>
        /// 删除赛事
        /// </summary>
        /// <param name="competitionId">赛事ID</param>
        /// <param name="userId">操作用户ID</param>
        /// <returns>操作结果</returns>
        Task<ApiResponse<bool>> DeleteAsync(int competitionId, int userId);

        /// <summary>
        /// 发布赛事
        /// </summary>
        /// <param name="competitionId">赛事ID</param>
        /// <param name="userId">操作用户ID</param>
        /// <returns>操作结果</returns>
        Task<ApiResponse<bool>> PublishAsync(int competitionId, int userId);

        /// <summary>
        /// 取消赛事
        /// </summary>
        /// <param name="competitionId">赛事ID</param>
        /// <param name="userId">操作用户ID</param>
        /// <returns>操作结果</returns>
        Task<ApiResponse<bool>> CancelAsync(int competitionId, int userId);

        #endregion

        #region 赛事查询

        /// <summary>
        /// 获取赛事列表（分页）
        /// </summary>
        /// <param name="query">分页查询参数</param>
        /// <param name="status">状态过滤</param>
        /// <param name="category">类型过滤</param>
        /// <returns>分页结果</returns>
        Task<ApiResponse<PagedResult<CompetitionListResponse>>> GetListAsync(PagingQuery query, int? status = null, string? category = null);

        /// <summary>
        /// 获取我组织的赛事列表
        /// </summary>
        /// <param name="organizerId">组织者ID</param>
        /// <param name="query">分页查询参数</param>
        /// <returns>分页结果</returns>
        Task<ApiResponse<PagedResult<CompetitionListResponse>>> GetMyOrganizedAsync(int organizerId, PagingQuery query);

        /// <summary>
        /// 获取赛事详情
        /// </summary>
        /// <param name="competitionId">赛事ID</param>
        /// <param name="userId">用户ID（用于权限检查）</param>
        /// <returns>赛事详情</returns>
        Task<ApiResponse<CompetitionDetailResponse>> GetByIdAsync(int competitionId, int? userId = null);

        #endregion

        #region 评分标准管理

        /// <summary>
        /// 添加评分标准
        /// </summary>
        /// <param name="request">创建请求</param>
        /// <param name="userId">操作用户ID</param>
        /// <returns>评分标准</returns>
        Task<ApiResponse<ScoringCriterionResponse>> AddScoringCriterionAsync(CreateScoringCriterionRequest request, int userId);

        /// <summary>
        /// 更新评分标准
        /// </summary>
        /// <param name="criterionId">评分标准ID</param>
        /// <param name="request">更新请求</param>
        /// <param name="userId">操作用户ID</param>
        /// <returns>评分标准</returns>
        Task<ApiResponse<ScoringCriterionResponse>> UpdateScoringCriterionAsync(int criterionId, CreateScoringCriterionRequest request, int userId);

        /// <summary>
        /// 删除评分标准
        /// </summary>
        /// <param name="criterionId">评分标准ID</param>
        /// <param name="userId">操作用户ID</param>
        /// <returns>操作结果</returns>
        Task<ApiResponse<bool>> DeleteScoringCriterionAsync(int criterionId, int userId);

        /// <summary>
        /// 获取赛事的评分标准列表
        /// </summary>
        /// <param name="competitionId">赛事ID</param>
        /// <returns>评分标准列表</returns>
        Task<ApiResponse<List<ScoringCriterionResponse>>> GetScoringCriteriaAsync(int competitionId);

        #endregion

        #region 状态管理

        /// <summary>
        /// 更新赛事状态（自动根据时间推进）
        /// </summary>
        /// <param name="competitionId">赛事ID</param>
        /// <returns>操作结果</returns>
        Task<ApiResponse<bool>> UpdateStatusAutomaticallyAsync(int competitionId);

        /// <summary>
        /// 批量更新所有赛事状态
        /// </summary>
        /// <returns>操作结果</returns>
        Task<ApiResponse<int>> BatchUpdateStatusAsync();

        #endregion
    }
}
