using CampusCompetitionSystem.Core.DTOs;
using Microsoft.AspNetCore.Http;

namespace CampusCompetitionSystem.Core.Interfaces
{
    /// <summary>
    /// 作品服务接口
    /// </summary>
    public interface IWorkService
    {
        #region 作品管理

        /// <summary>
        /// 创建/保存作品草稿
        /// </summary>
        /// <param name="request">保存请求</param>
        /// <param name="userId">用户ID</param>
        /// <returns>作品详情</returns>
        Task<ApiResponse<WorkDetailResponse>> SaveDraftAsync(SaveWorkRequest request, int userId);

        /// <summary>
        /// 更新作品
        /// </summary>
        /// <param name="workId">作品ID</param>
        /// <param name="request">保存请求</param>
        /// <param name="userId">用户ID</param>
        /// <returns>作品详情</returns>
        Task<ApiResponse<WorkDetailResponse>> UpdateAsync(int workId, SaveWorkRequest request, int userId);

        /// <summary>
        /// 提交作品
        /// </summary>
        /// <param name="workId">作品ID</param>
        /// <param name="userId">用户ID</param>
        /// <returns>操作结果</returns>
        Task<ApiResponse<bool>> SubmitAsync(int workId, int userId);

        /// <summary>
        /// 撤回作品（修改为草稿状态）
        /// </summary>
        /// <param name="workId">作品ID</param>
        /// <param name="userId">用户ID</param>
        /// <returns>操作结果</returns>
        Task<ApiResponse<bool>> WithdrawAsync(int workId, int userId);

        /// <summary>
        /// 删除作品
        /// </summary>
        /// <param name="workId">作品ID</param>
        /// <param name="userId">用户ID</param>
        /// <returns>操作结果</returns>
        Task<ApiResponse<bool>> DeleteAsync(int workId, int userId);

        #endregion

        #region 文件管理

        /// <summary>
        /// 上传作品文件
        /// </summary>
        /// <param name="workId">作品ID</param>
        /// <param name="file">文件</param>
        /// <param name="userId">用户ID</param>
        /// <param name="description">文件描述</param>
        /// <returns>文件信息</returns>
        Task<ApiResponse<WorkFileResponse>> UploadFileAsync(int workId, IFormFile file, int userId, string? description = null);

        /// <summary>
        /// 删除作品文件
        /// </summary>
        /// <param name="fileId">文件ID</param>
        /// <param name="userId">用户ID</param>
        /// <returns>操作结果</returns>
        Task<ApiResponse<bool>> DeleteFileAsync(int fileId, int userId);

        #endregion

        #region 查询操作

        /// <summary>
        /// 获取赛事的作品列表
        /// </summary>
        /// <param name="competitionId">赛事ID</param>
        /// <param name="query">分页查询参数</param>
        /// <param name="status">状态过滤</param>
        /// <param name="userId">操作用户ID（用于权限检查）</param>
        /// <returns>分页结果</returns>
        Task<ApiResponse<PagedResult<WorkListResponse>>> GetByCompetitionAsync(
            int competitionId, PagingQuery query, int? status = null, int? userId = null);

        /// <summary>
        /// 获取我的作品列表
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="query">分页查询参数</param>
        /// <param name="competitionId">赛事ID过滤（可选）</param>
        /// <returns>分页结果</returns>
        Task<ApiResponse<PagedResult<WorkListResponse>>> GetMyWorksAsync(
            int userId, PagingQuery query, int? competitionId = null);

        /// <summary>
        /// 获取作品详情（作者视角）
        /// </summary>
        /// <param name="workId">作品ID</param>
        /// <param name="userId">用户ID</param>
        /// <returns>作品详情</returns>
        Task<ApiResponse<WorkDetailResponse>> GetByIdAsync(int workId, int userId);

        /// <summary>
        /// 获取盲审作品详情（隐藏作者信息）
        /// </summary>
        /// <param name="workId">作品ID</param>
        /// <param name="judgeId">评委ID</param>
        /// <returns>盲审作品详情</returns>
        Task<ApiResponse<BlindWorkDetailResponse>> GetBlindDetailAsync(int workId, int judgeId);

        #endregion

        #region 盲审编号

        /// <summary>
        /// 生成盲审编号
        /// </summary>
        /// <param name="competitionId">赛事ID</param>
        /// <returns>操作结果</returns>
        Task<ApiResponse<int>> GenerateBlindReviewCodesAsync(int competitionId);

        #endregion
    }
}
