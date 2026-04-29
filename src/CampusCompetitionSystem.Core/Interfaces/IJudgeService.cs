using CampusCompetitionSystem.Core.DTOs;

namespace CampusCompetitionSystem.Core.Interfaces
{
    /// <summary>
    /// 评委服务接口
    /// </summary>
    public interface IJudgeService
    {
        #region 评委分组管理

        /// <summary>
        /// 创建评委分组
        /// </summary>
        /// <param name="request">创建请求</param>
        /// <param name="userId">操作用户ID</param>
        /// <returns>分组详情</returns>
        Task<ApiResponse<JudgeGroupDetailResponse>> CreateGroupAsync(CreateJudgeGroupRequest request, int userId);

        /// <summary>
        /// 更新评委分组
        /// </summary>
        /// <param name="groupId">分组ID</param>
        /// <param name="request">创建请求</param>
        /// <param name="userId">操作用户ID</param>
        /// <returns>分组详情</returns>
        Task<ApiResponse<JudgeGroupDetailResponse>> UpdateGroupAsync(int groupId, CreateJudgeGroupRequest request, int userId);

        /// <summary>
        /// 删除评委分组
        /// </summary>
        /// <param name="groupId">分组ID</param>
        /// <param name="userId">操作用户ID</param>
        /// <returns>操作结果</returns>
        Task<ApiResponse<bool>> DeleteGroupAsync(int groupId, int userId);

        /// <summary>
        /// 添加评委到分组
        /// </summary>
        /// <param name="groupId">分组ID</param>
        /// <param name="request">添加请求</param>
        /// <param name="userId">操作用户ID</param>
        /// <returns>操作结果</returns>
        Task<ApiResponse<int>> AddJudgesToGroupAsync(int groupId, AddJudgesToGroupRequest request, int userId);

        /// <summary>
        /// 从分组移除评委
        /// </summary>
        /// <param name="groupId">分组ID</param>
        /// <param name="judgeUserId">评委用户ID</param>
        /// <param name="userId">操作用户ID</param>
        /// <returns>操作结果</returns>
        Task<ApiResponse<bool>> RemoveJudgeFromGroupAsync(int groupId, int judgeUserId, int userId);

        #endregion

        #region 分组查询

        /// <summary>
        /// 获取赛事的评委分组列表
        /// </summary>
        /// <param name="competitionId">赛事ID</param>
        /// <param name="userId">操作用户ID</param>
        /// <returns>分组列表</returns>
        Task<ApiResponse<List<JudgeGroupResponse>>> GetGroupsByCompetitionAsync(int competitionId, int userId);

        /// <summary>
        /// 获取评委分组详情
        /// </summary>
        /// <param name="groupId">分组ID</param>
        /// <param name="userId">操作用户ID</param>
        /// <returns>分组详情</returns>
        Task<ApiResponse<JudgeGroupDetailResponse>> GetGroupByIdAsync(int groupId, int userId);

        /// <summary>
        /// 获取我参与的分组列表
        /// </summary>
        /// <param name="judgeId">评委ID</param>
        /// <param name="competitionId">赛事ID过滤（可选）</param>
        /// <returns>分组列表</returns>
        Task<ApiResponse<List<JudgeGroupResponse>>> GetMyGroupsAsync(int judgeId, int? competitionId = null);

        #endregion

        #region 作品分配

        /// <summary>
        /// 自动分配作品到评委
        /// </summary>
        /// <param name="competitionId">赛事ID</param>
        /// <param name="request">分配参数</param>
        /// <param name="userId">操作用户ID</param>
        /// <returns>分配数量</returns>
        Task<ApiResponse<int>> AutoAssignWorksAsync(int competitionId, AutoAssignWorksRequest request, int userId);

        /// <summary>
        /// 手动分配作品
        /// </summary>
        /// <param name="groupId">分组ID</param>
        /// <param name="workIds">作品ID列表</param>
        /// <param name="judgeIds">评委ID列表</param>
        /// <param name="userId">操作用户ID</param>
        /// <returns>分配数量</returns>
        Task<ApiResponse<int>> ManualAssignWorksAsync(int groupId, List<int> workIds, List<int> judgeIds, int userId);

        /// <summary>
        /// 取消分配
        /// </summary>
        /// <param name="assignmentId">分配ID</param>
        /// <param name="userId">操作用户ID</param>
        /// <returns>操作结果</returns>
        Task<ApiResponse<bool>> CancelAssignmentAsync(int assignmentId, int userId);

        #endregion

        #region 评分操作

        /// <summary>
        /// 提交评分
        /// </summary>
        /// <param name="request">评分请求</param>
        /// <param name="judgeId">评委ID</param>
        /// <returns>操作结果</returns>
        Task<ApiResponse<bool>> SubmitScoreAsync(SubmitScoreRequest request, int judgeId);

        /// <summary>
        /// 更新评分
        /// </summary>
        /// <param name="scoreId">评分记录ID</param>
        /// <param name="request">评分请求</param>
        /// <param name="judgeId">评委ID</param>
        /// <returns>操作结果</returns>
        Task<ApiResponse<bool>> UpdateScoreAsync(int scoreId, SubmitScoreRequest request, int judgeId);

        /// <summary>
        /// 获取我的待评分作品列表
        /// </summary>
        /// <param name="judgeId">评委ID</param>
        /// <param name="competitionId">赛事ID过滤（可选）</param>
        /// <param name="onlyPending">是否只显示未评分的</param>
        /// <returns>分配列表</returns>
        Task<ApiResponse<List<JudgeAssignmentResponse>>> GetMyAssignmentsAsync(int judgeId, int? competitionId = null, bool onlyPending = true);

        /// <summary>
        /// 获取我对某个作品的评分详情
        /// </summary>
        /// <param name="workId">作品ID</param>
        /// <param name="judgeId">评委ID</param>
        /// <returns>评分详情</returns>
        Task<ApiResponse<ScoreDetailResponse>> GetMyScoreAsync(int workId, int judgeId);

        #endregion
    }
}
