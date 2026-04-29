using CampusCompetitionSystem.Core.DTOs;

namespace CampusCompetitionSystem.Core.Interfaces
{
    /// <summary>
    /// 归档查询服务接口
    /// </summary>
    public interface IArchiveService
    {
        #region 赛事归档

        /// <summary>
        /// 归档赛事
        /// </summary>
        /// <param name="competitionId">赛事ID</param>
        /// <param name="userId">操作用户ID</param>
        /// <returns>操作结果</returns>
        Task<ApiResponse<bool>> ArchiveCompetitionAsync(int competitionId, int userId);

        /// <summary>
        /// 取消归档
        /// </summary>
        /// <param name="competitionId">赛事ID</param>
        /// <param name="userId">操作用户ID</param>
        /// <returns>操作结果</returns>
        Task<ApiResponse<bool>> UnarchiveCompetitionAsync(int competitionId, int userId);

        #endregion

        #region 归档查询

        /// <summary>
        /// 获取已归档的赛事列表
        /// </summary>
        /// <param name="query">分页查询参数</param>
        /// <param name="year">年份过滤（可选）</param>
        /// <param name="category">类型过滤（可选）</param>
        /// <param name="level">级别过滤（可选）</param>
        /// <returns>分页结果</returns>
        Task<ApiResponse<PagedResult<ArchivedCompetitionResponse>>> GetArchivedCompetitionsAsync(
            PagingQuery query, int? year = null, string? category = null, string? level = null);

        /// <summary>
        /// 获取归档赛事详情
        /// </summary>
        /// <param name="competitionId">赛事ID</param>
        /// <returns>归档赛事详情</returns>
        Task<ApiResponse<ArchivedCompetitionResponse>> GetArchivedCompetitionAsync(int competitionId);

        /// <summary>
        /// 获取归档作品详情
        /// </summary>
        /// <param name="workId">作品ID</param>
        /// <returns>归档作品详情</returns>
        Task<ApiResponse<ArchivedWorkDetailResponse>> GetArchivedWorkAsync(int workId);

        /// <summary>
        /// 搜索归档赛事
        /// </summary>
        /// <param name="keyword">关键词</param>
        /// <param name="query">分页查询参数</param>
        /// <returns>分页结果</returns>
        Task<ApiResponse<PagedResult<ArchivedCompetitionResponse>>> SearchArchivedCompetitionsAsync(
            string keyword, PagingQuery query);

        #endregion

        #region 统计信息

        /// <summary>
        /// 获取归档统计信息
        /// </summary>
        /// <returns>统计信息</returns>
        Task<ApiResponse<ArchiveStatistics>> GetArchiveStatisticsAsync();

        /// <summary>
        /// 获取各年份赛事数量
        /// </summary>
        /// <returns>年份统计列表</returns>
        Task<ApiResponse<List<YearlyStatistics>>> GetYearlyStatisticsAsync();

        #endregion
    }

    /// <summary>
    /// 归档统计信息
    /// </summary>
    public class ArchiveStatistics
    {
        /// <summary>
        /// 总赛事数
        /// </summary>
        public int TotalCompetitions { get; set; }

        /// <summary>
        /// 已归档赛事数
        /// </summary>
        public int ArchivedCompetitions { get; set; }

        /// <summary>
        /// 总参赛人数
        /// </summary>
        public int TotalParticipants { get; set; }

        /// <summary>
        /// 总作品数
        /// </summary>
        public int TotalWorks { get; set; }

        /// <summary>
        /// 获奖作品数
        /// </summary>
        public int AwardedWorks { get; set; }
    }

    /// <summary>
    /// 年度统计
    /// </summary>
    public class YearlyStatistics
    {
        /// <summary>
        /// 年份
        /// </summary>
        public int Year { get; set; }

        /// <summary>
        /// 赛事数量
        /// </summary>
        public int CompetitionCount { get; set; }

        /// <summary>
        /// 参赛人数
        /// </summary>
        public int ParticipantCount { get; set; }

        /// <summary>
        /// 作品数量
        /// </summary>
        public int WorkCount { get; set; }
    }
}
