using Microsoft.EntityFrameworkCore;
using BCrypt.Net;
using CampusCompetitionSystem.Core.DTOs;
using CampusCompetitionSystem.Core.Entities;
using CampusCompetitionSystem.Core.Extensions;
using CampusCompetitionSystem.Core.Interfaces;
using CampusCompetitionSystem.Infrastructure.Data;

namespace CampusCompetitionSystem.Infrastructure.Services
{
    /// <summary>
    /// 认证服务实现
    /// </summary>
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly IJwtTokenService _jwtTokenService;

        public AuthService(AppDbContext context, IJwtTokenService jwtTokenService)
        {
            _context = context;
            _jwtTokenService = jwtTokenService;
        }

        #region 登录

        /// <summary>
        /// 用户登录
        /// </summary>
        public async Task<ApiResponse<LoginResponse>> LoginAsync(LoginRequest request)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Username == request.Username);

            if (user == null)
            {
                return ApiResponse<LoginResponse>.Fail("用户名或密码错误", 401);
            }

            if (!user.IsActive)
            {
                return ApiResponse<LoginResponse>.Fail("账户已被禁用，请联系管理员", 403);
            }

            if (!BCrypt.Verify(request.Password, user.PasswordHash))
            {
                return ApiResponse<LoginResponse>.Fail("用户名或密码错误", 401);
            }

            var (token, expiresAt) = _jwtTokenService.GenerateToken(user);

            user.LastLoginAt = DateTime.Now;
            await _context.SaveChangesAsync();

            var response = new LoginResponse
            {
                UserId = user.Id,
                Username = user.Username,
                RealName = user.RealName,
                RoleId = user.RoleId,
                RoleCode = user.Role?.RoleCode ?? SystemRoles.Student,
                RoleName = user.Role?.RoleName ?? "学生",
                Token = token,
                ExpiresAt = expiresAt
            };

            return ApiResponse<LoginResponse>.Ok(response, "登录成功");
        }

        #endregion

        #region 注册

        /// <summary>
        /// 用户注册（学生）
        /// </summary>
        public async Task<ApiResponse<UserInfoResponse>> RegisterStudentAsync(RegisterRequest request)
        {
            if (await _context.Users.AnyAsync(u => u.Username == request.Username))
            {
                return ApiResponse<UserInfoResponse>.Fail("用户名已存在", 400);
            }

            if (!string.IsNullOrEmpty(request.StudentNo) && 
                await _context.Users.AnyAsync(u => u.StudentNo == request.StudentNo))
            {
                return ApiResponse<UserInfoResponse>.Fail("该学号/工号已被注册", 400);
            }

            var studentRole = await _context.Roles
                .FirstOrDefaultAsync(r => r.RoleCode == SystemRoles.Student);

            if (studentRole == null)
            {
                return ApiResponse<UserInfoResponse>.Fail("系统角色配置错误", 500);
            }

            var user = new User
            {
                Username = request.Username,
                PasswordHash = BCrypt.HashPassword(request.Password),
                RealName = request.RealName,
                Email = request.Email,
                Phone = request.Phone,
                RoleId = studentRole.Id,
                StudentNo = request.StudentNo,
                Department = request.Department,
                Major = request.Major,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            await _context.Entry(user).Reference(u => u.Role).LoadAsync();

            var userInfo = MapToUserInfoResponse(user);
            return ApiResponse<UserInfoResponse>.Ok(userInfo, "注册成功");
        }

        #endregion

        #region 用户信息

        /// <summary>
        /// 获取当前登录用户信息
        /// </summary>
        public async Task<ApiResponse<UserInfoResponse>> GetCurrentUserInfoAsync(int userId)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
            {
                return ApiResponse<UserInfoResponse>.Fail("用户不存在", 404);
            }

            var userInfo = MapToUserInfoResponse(user);
            return ApiResponse<UserInfoResponse>.Ok(userInfo);
        }

        /// <summary>
        /// 修改密码
        /// </summary>
        public async Task<ApiResponse<bool>> ChangePasswordAsync(int userId, ChangePasswordRequest request)
        {
            var user = await _context.Users.FindAsync(userId);

            if (user == null)
            {
                return ApiResponse<bool>.Fail("用户不存在", 404);
            }

            if (!BCrypt.Verify(request.OldPassword, user.PasswordHash))
            {
                return ApiResponse<bool>.Fail("原密码错误", 400);
            }

            user.PasswordHash = BCrypt.HashPassword(request.NewPassword);
            await _context.SaveChangesAsync();

            return ApiResponse<bool>.Ok(true, "密码修改成功");
        }

        /// <summary>
        /// 更新用户信息
        /// </summary>
        public async Task<ApiResponse<UserInfoResponse>> UpdateUserInfoAsync(int userId, UpdateUserRequest request)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
            {
                return ApiResponse<UserInfoResponse>.Fail("用户不存在", 404);
            }

            if (!string.IsNullOrEmpty(request.RealName))
                user.RealName = request.RealName;

            if (request.Email != null)
                user.Email = request.Email;

            if (request.Phone != null)
                user.Phone = request.Phone;

            if (request.Department != null)
                user.Department = request.Department;

            if (request.Major != null)
                user.Major = request.Major;

            await _context.SaveChangesAsync();

            var userInfo = MapToUserInfoResponse(user);
            return ApiResponse<UserInfoResponse>.Ok(userInfo, "信息更新成功");
        }

        #endregion

        #region 权限验证

        /// <summary>
        /// 验证用户权限
        /// </summary>
        public async Task<bool> VerifyRoleAsync(int userId, string requiredRole)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null || user.Role == null)
                return false;

            if (user.Role.RoleCode == SystemRoles.Admin)
                return true;

            return user.Role.RoleCode == requiredRole;
        }

        /// <summary>
        /// 验证用户是否为赛事组织者
        /// </summary>
        public async Task<bool> VerifyCompetitionOrganizerAsync(int userId, int competitionId)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null || user.Role == null)
                return false;

            if (user.Role.RoleCode == SystemRoles.Admin)
                return true;

            var competition = await _context.Competitions
                .FirstOrDefaultAsync(c => c.Id == competitionId);

            return competition != null && competition.OrganizerId == userId;
        }

        /// <summary>
        /// 验证用户是否为赛事评委
        /// </summary>
        public async Task<bool> VerifyCompetitionJudgeAsync(int userId, int competitionId)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null || user.Role == null)
                return false;

            if (user.Role.RoleCode == SystemRoles.Admin)
                return true;

            return await _context.JudgeGroupMembers
                .AnyAsync(m => 
                    m.UserId == userId && 
                    m.JudgeGroup != null && 
                    m.JudgeGroup.CompetitionId == competitionId);
        }

        #endregion

        #region 私有方法

        /// <summary>
        /// 映射用户实体到用户信息响应
        /// </summary>
        private static UserInfoResponse MapToUserInfoResponse(User user)
        {
            return new UserInfoResponse
            {
                Id = user.Id,
                Username = user.Username,
                RealName = user.RealName,
                Email = user.Email,
                Phone = user.Phone,
                RoleId = user.RoleId,
                RoleCode = user.Role?.RoleCode ?? SystemRoles.Student,
                RoleName = user.Role?.RoleName ?? "学生",
                StudentNo = user.StudentNo,
                Department = user.Department,
                Major = user.Major,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt,
                LastLoginAt = user.LastLoginAt
            };
        }

        #endregion
    }
}
