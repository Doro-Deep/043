using CampusCompetitionSystem.Core.DTOs;

namespace CampusCompetitionSystem.Core.Interfaces
{
    /// <summary>
    /// 排名与获奖评定服务接口
    /// </summary>
    public interface IRankingService
    {
        #region 评分统计

        /// <summary>
        /// 计算作品的最终评分
        /// </summary>
        /// <param name="workId">作品ID</param>
        /// <returns>操作结果</returns>
        Task<ApiResponse<bool>> CalculateWorkFinalScoreAsync(int workId);

        /// <summary>
        /// 批量计算赛事所有作品的最终评分
        /// </summary>
        /// <param name="competitionId">赛事ID</param>
        /// <returns>处理数量</returns>
        Task<ApiResponse<int>> CalculateAllFinalScoresAsync(int competitionId);

        #endregion

        #region 排名计算

        /// <summary>
        /// 计算赛事排名
        /// </summary>
        /// <param name="competitionId">赛事ID</param>
        /// <param name="useTrimmedAverage">是否使用去掉最高分最低分的平均分</param>
        /// <returns>排名列表</returns>
        Task<ApiResponse<List<RankingResponse>>> CalculateRankingAsync(int competitionId, bool useTrimmedAverage = true);

        /// <summary>
        /// 获取赛事排名（已计算好的）
        /// </summary>
        /// <param name="competitionId">赛事ID</param>
        /// <param name="query">分页查询参数</param>
        /// <returns>分页排名结果</returns>
        Task<ApiResponse<PagedResult<RankingResponse>>> GetRankingAsync(int competitionId, PagingQuery query);

        #endregion

        #region 奖项设置

        /// <summary>
        /// 创建奖项设置
        /// </summary>
        /// <param name="request">创建请求</param>
        /// <param name="userId">操作用户ID</param>
        /// <returns>奖项设置</returns>
        Task<ApiResponse<AwardSettingResponse>> CreateAwardSettingAsync(CreateAwardSettingRequest request, int userId);

        /// <summary>
        /// 更新奖项设置
        /// </summary>
        /// <param name="settingId">设置ID</param>
        /// <param name="request">更新请求</param>
        /// <param name="userId">操作用户ID</param>
        /// <returns>奖项设置</returns>
        Task<ApiResponse<AwardSettingResponse>> UpdateAwardSettingAsync(int settingId, CreateAwardSettingRequest request, int userId);

        /// <summary>
        /// 删除奖项设置
        /// </summary>
        /// <param name="settingId">设置ID</param>
        /// <param name="userId">操作用户ID</param>
        /// <returns>操作结果</returns>
        Task<ApiResponse<bool>> DeleteAwardSettingAsync(int settingId, int userId);

        /// <summary>
        /// 获取赛事的奖项设置列表
        /// </summary>
        /// <param name="competitionId">赛事ID</param>
        /// <returns>奖项设置列表</returns>
        Task<ApiResponse<List<AwardSettingResponse>>> GetAwardSettingsAsync(int competitionId);

        #endregion

        #region 获奖评定

        /// <summary>
        /// 自动评定获奖
        /// </summary>
        /// <param name="competitionId">赛事ID</param>
        /// <param name="userId">操作用户ID</param>
        /// <returns>获奖数量</returns>
        Task<ApiResponse<int>> AutoAwardAsync(int competitionId, int userId);

        /// <summary>
        /// 手动调整获奖
        /// </summary>
        /// <param name="workId">作品ID</param>
        /// <param name="awardSettingId">奖项设置ID</param>
        /// <param name="userId">操作用户ID</param>
        /// <returns>操作结果</returns>
        Task<ApiResponse<bool>> ManualAwardAsync(int workId, int awardSettingId, int userId);

        /// <summary>
        /// 取消获奖
        /// </summary>
        /// <param name="awardRecordId">获奖记录ID</param>
        /// <param name="userId">操作用户ID</param>
        /// <returns>操作结果</returns>
        Task<ApiResponse<bool>> CancelAwardAsync(int awardRecordId, int userId);

        /// <summary>
        /// 公示获奖结果
        /// </summary>
        /// <param name="competitionId">赛事ID</param>
        /// <param name="userId">操作用户ID</param>
        /// <returns>操作结果</returns>
        Task<ApiResponse<bool>> PublishAwardResultAsync(int competitionId, int userId);

        #endregion

        #region 获奖查询

        /// <summary>
        /// 获取赛事获奖列表
        /// </summary>
        /// <param name="competitionId">赛事ID</param>
        /// <param name="onlyPublished">是否只显示已公示的</param>
        /// <returns>获奖列表</returns>
        Task<ApiResponse<List<AwardRecordResponse>>> GetAwardRecordsAsync(int competitionId, bool onlyPublished = false);

        /// <summary>
        /// 获取我的获奖记录
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="query">分页查询参数</param>
        /// <returns>分页结果</returns>
        Task<ApiResponse<PagedResult<AwardRecordResponse>>> GetMyAwardsAsync(int userId, PagingQuery query);

        /// <summary>
        /// 生成证书编号
        /// </summary>
        /// <param name="awardRecordId">获奖记录ID</param>
        /// <returns>证书编号</returns>
        Task<ApiResponse<string>> GenerateCertificateNumberAsync(int awardRecordId);

        #endregion
    }
}
