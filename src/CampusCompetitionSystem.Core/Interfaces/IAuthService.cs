using CampusCompetitionSystem.Core.DTOs;

namespace CampusCompetitionSystem.Core.Interfaces
{
    /// <summary>
    /// 认证服务接口
    /// </summary>
    public interface IAuthService
    {
        /// <summary>
        /// 用户登录
        /// </summary>
        /// <param name="request">登录请求参数</param>
        /// <returns>登录响应</returns>
        Task<ApiResponse<LoginResponse>> LoginAsync(LoginRequest request);

        /// <summary>
        /// 用户注册（学生）
        /// </summary>
        /// <param name="request">注册请求参数</param>
        /// <returns>用户信息</returns>
        Task<ApiResponse<UserInfoResponse>> RegisterStudentAsync(RegisterRequest request);

        /// <summary>
        /// 获取当前登录用户信息
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <returns>用户信息</returns>
        Task<ApiResponse<UserInfoResponse>> GetCurrentUserInfoAsync(int userId);

        /// <summary>
        /// 修改密码
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="request">修改密码请求</param>
        /// <returns>操作结果</returns>
        Task<ApiResponse<bool>> ChangePasswordAsync(int userId, ChangePasswordRequest request);

        /// <summary>
        /// 更新用户信息
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="request">更新请求</param>
        /// <returns>更新后的用户信息</returns>
        Task<ApiResponse<UserInfoResponse>> UpdateUserInfoAsync(int userId, UpdateUserRequest request);

        /// <summary>
        /// 验证用户权限
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="requiredRole">需要的角色代码</param>
        /// <returns>是否有权限</returns>
        Task<bool> VerifyRoleAsync(int userId, string requiredRole);

        /// <summary>
        /// 验证用户是否为赛事组织者
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="competitionId">赛事ID</param>
        /// <returns>是否为组织者</returns>
        Task<bool> VerifyCompetitionOrganizerAsync(int userId, int competitionId);

        /// <summary>
        /// 验证用户是否为评委
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="competitionId">赛事ID</param>
        /// <returns>是否为该赛事评委</returns>
        Task<bool> VerifyCompetitionJudgeAsync(int userId, int competitionId);
    }
}
