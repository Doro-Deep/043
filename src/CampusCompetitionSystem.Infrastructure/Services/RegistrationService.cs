using Microsoft.EntityFrameworkCore;
using CampusCompetitionSystem.Core.DTOs;
using CampusCompetitionSystem.Core.Entities;
using CampusCompetitionSystem.Core.Extensions;
using CampusCompetitionSystem.Core.Interfaces;
using CampusCompetitionSystem.Infrastructure.Data;

namespace CampusCompetitionSystem.Infrastructure.Services
{
    /// <summary>
    /// 报名服务实现
    /// </summary>
    public class RegistrationService : IRegistrationService
    {
        private readonly AppDbContext _context;
        private readonly IAuthService _authService;

        public RegistrationService(AppDbContext context, IAuthService authService)
        {
            _context = context;
            _authService = authService;
        }

        #region 报名操作

        /// <summary>
        /// 提交报名申请
        /// </summary>
        public async Task<ApiResponse<RegistrationDetailResponse>> SubmitAsync(
            SubmitRegistrationRequest request, int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                return ApiResponse<RegistrationDetailResponse>.Fail("用户不存在", 404);
            }

            var competition = await _context.Competitions.FindAsync(request.CompetitionId);
            if (competition == null)
            {
                return ApiResponse<RegistrationDetailResponse>.Fail("赛事不存在", 404);
            }

            if (competition.Status != (int)CompetitionStatus.Registration)
            {
                return ApiResponse<RegistrationDetailResponse>.Fail("该赛事当前不接受报名", 400);
            }

            var now = DateTime.Now;
            if (now < competition.RegistrationStartTime || now > competition.RegistrationEndTime)
            {
                return ApiResponse<RegistrationDetailResponse>.Fail("不在报名时间范围内", 400);
            }

            var existingRegistration = await _context.Registrations
                .FirstOrDefaultAsync(r => 
                    r.CompetitionId == request.CompetitionId && 
                    (r.UserId == userId || 
                     r.TeamMembers.Any(tm => tm.UserId == userId)));

            if (existingRegistration != null)
            {
                return ApiResponse<RegistrationDetailResponse>.Fail("您已经报名过该赛事", 400);
            }

            if (competition.MaxParticipants > 0)
            {
                var approvedCount = await _context.Registrations
                    .CountAsync(r => 
                        r.CompetitionId == request.CompetitionId && 
                        r.Status == (int)RegistrationStatus.Approved);

                if (approvedCount >= competition.MaxParticipants)
                {
                    return ApiResponse<RegistrationDetailResponse>.Fail("报名人数已达上限", 400);
                }
            }

            if (competition.IsTeamCompetition)
            {
                if (string.IsNullOrEmpty(request.TeamName))
                {
                    return ApiResponse<RegistrationDetailResponse>.Fail("团队赛事必须填写团队名称", 400);
                }

                if (request.TeamMemberUserIds != null && request.TeamMemberUserIds.Any())
                {
                    if (request.TeamMemberUserIds.Count + 1 > competition.MaxTeamSize)
                    {
                        return ApiResponse<RegistrationDetailResponse>.Fail(
                            $"团队人数不能超过{competition.MaxTeamSize}人", 400);
                    }
                }
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var registration = new Registration
                {
                    CompetitionId = request.CompetitionId,
                    UserId = userId,
                    TeamName = competition.IsTeamCompetition ? request.TeamName : null,
                    Status = (int)RegistrationStatus.Pending,
                    CreatedAt = DateTime.Now
                };

                _context.Registrations.Add(registration);
                await _context.SaveChangesAsync();

                if (competition.IsTeamCompetition && request.TeamMemberUserIds != null)
                {
                    foreach (var memberId in request.TeamMemberUserIds)
                    {
                        var memberAlreadyIn = await _context.Registrations
                            .AnyAsync(r => 
                                r.CompetitionId == request.CompetitionId && 
                                (r.UserId == memberId || 
                                 r.TeamMembers.Any(tm => tm.UserId == memberId)));

                        if (memberAlreadyIn)
                        {
                            await transaction.RollbackAsync();
                            return ApiResponse<RegistrationDetailResponse>.Fail(
                                $"用户ID {memberId} 已报名该赛事", 400);
                        }

                        var teamMember = new TeamMember
                        {
                            RegistrationId = registration.Id,
                            UserId = memberId,
                            IsLeader = false,
                            CreatedAt = DateTime.Now
                        };

                        _context.TeamMembers.Add(teamMember);
                    }

                    var leaderMember = new TeamMember
                    {
                        RegistrationId = registration.Id,
                        UserId = userId,
                        IsLeader = true,
                        RoleInTeam = "队长",
                        CreatedAt = DateTime.Now
                    };

                    _context.TeamMembers.Add(leaderMember);
                    await _context.SaveChangesAsync();
                }

                await transaction.CommitAsync();

                await _context.Entry(registration)
                    .Reference(r => r.Competition)
                    .LoadAsync();

                await _context.Entry(registration)
                    .Reference(r => r.User)
                    .LoadAsync();

                await _context.Entry(registration)
                    .Collection(r => r.TeamMembers)
                    .Query()
                    .Include(tm => tm.User)
                    .LoadAsync();

                var response = MapToRegistrationDetailResponse(registration);
                return ApiResponse<RegistrationDetailResponse>.Ok(response, "报名提交成功，等待审核");
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        /// <summary>
        /// 取消报名
        /// </summary>
        public async Task<ApiResponse<bool>> CancelAsync(int registrationId, int userId)
        {
            var registration = await _context.Registrations
                .Include(r => r.Competition)
                .FirstOrDefaultAsync(r => r.Id == registrationId);

            if (registration == null)
            {
                return ApiResponse<bool>.Fail("报名记录不存在", 404);
            }

            if (registration.UserId != userId)
            {
                return ApiResponse<bool>.Fail("没有权限取消该报名", 403);
            }

            if (registration.Status == (int)RegistrationStatus.Cancelled)
            {
                return ApiResponse<bool>.Fail("该报名已取消", 400);
            }

            if (registration.Status != (int)RegistrationStatus.Pending &&
                registration.Status != (int)RegistrationStatus.Approved)
            {
                return ApiResponse<bool>.Fail("该报名无法取消", 400);
            }

            if (registration.Competition != null &&
                DateTime.Now > registration.Competition.RegistrationEndTime)
            {
                return ApiResponse<bool>.Fail("报名时间已结束，无法取消", 400);
            }

            registration.Status = (int)RegistrationStatus.Cancelled;
            await _context.SaveChangesAsync();

            return ApiResponse<bool>.Ok(true, "报名已取消");
        }

        #endregion

        #region 审核操作

        /// <summary>
        /// 审核报名
        /// </summary>
        public async Task<ApiResponse<bool>> ReviewAsync(
            int registrationId, ReviewRegistrationRequest request, int reviewerId)
        {
            var registration = await _context.Registrations
                .FirstOrDefaultAsync(r => r.Id == registrationId);

            if (registration == null)
            {
                return ApiResponse<bool>.Fail("报名记录不存在", 404);
            }

            if (!await _authService.VerifyCompetitionOrganizerAsync(reviewerId, registration.CompetitionId))
            {
                return ApiResponse<bool>.Fail("没有审核权限", 403);
            }

            if (registration.Status != (int)RegistrationStatus.Pending)
            {
                return ApiResponse<bool>.Fail("只能审核待审核的报名", 400);
            }

            registration.Status = request.Status;
            registration.ReviewedById = reviewerId;
            registration.ReviewComment = request.ReviewComment;
            registration.ReviewedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            var statusName = ((RegistrationStatus)request.Status).GetStatusName();
            return ApiResponse<bool>.Ok(true, $"报名已{statusName}");
        }

        /// <summary>
        /// 批量审核报名
        /// </summary>
        public async Task<ApiResponse<int>> BatchReviewAsync(
            List<int> registrationIds, ReviewRegistrationRequest request, int reviewerId)
        {
            var registrations = await _context.Registrations
                .Where(r => registrationIds.Contains(r.Id))
                .ToListAsync();

            if (!registrations.Any())
            {
                return ApiResponse<int>.Fail("没有找到有效的报名记录", 404);
            }

            var competitionIds = registrations.Select(r => r.CompetitionId).Distinct().ToList();
            foreach (var competitionId in competitionIds)
            {
                if (!await _authService.VerifyCompetitionOrganizerAsync(reviewerId, competitionId))
                {
                    return ApiResponse<int>.Fail("没有审核权限", 403);
                }
            }

            var now = DateTime.Now;
            var updatedCount = 0;

            foreach (var registration in registrations)
            {
                if (registration.Status == (int)RegistrationStatus.Pending)
                {
                    registration.Status = request.Status;
                    registration.ReviewedById = reviewerId;
                    registration.ReviewComment = request.ReviewComment;
                    registration.ReviewedAt = now;
                    updatedCount++;
                }
            }

            await _context.SaveChangesAsync();

            return ApiResponse<int>.Ok(updatedCount, $"已审核{updatedCount}条报名记录");
        }

        #endregion

        #region 查询操作

        /// <summary>
        /// 获取赛事的报名列表
        /// </summary>
        public async Task<ApiResponse<PagedResult<RegistrationListResponse>>> GetByCompetitionAsync(
            int competitionId, PagingQuery query, int? status = null, int? userId = null)
        {
            var competition = await _context.Competitions.FindAsync(competitionId);
            if (competition == null)
            {
                return ApiResponse<PagedResult<RegistrationListResponse>>.Fail("赛事不存在", 404);
            }

            var isOrganizer = userId.HasValue && 
                await _authService.VerifyCompetitionOrganizerAsync(userId.Value, competitionId);

            if (!isOrganizer)
            {
                return ApiResponse<PagedResult<RegistrationListResponse>>.Fail("没有权限查看", 403);
            }

            var queryable = _context.Registrations
                .Include(r => r.User)
                .Include(r => r.Competition)
                .Include(r => r.ReviewedBy)
                .Include(r => r.TeamMembers)
                .Where(r => r.CompetitionId == competitionId)
                .AsQueryable();

            if (status.HasValue)
            {
                queryable = queryable.Where(r => r.Status == status.Value);
            }

            if (!string.IsNullOrEmpty(query.Keyword))
            {
                queryable = queryable.Where(r => 
                    r.User!.RealName.Contains(query.Keyword) ||
                    r.TeamName!.Contains(query.Keyword) ||
                    r.User!.StudentNo!.Contains(query.Keyword));
            }

            var totalCount = await queryable.CountAsync();

            queryable = queryable.OrderByDescending(r => r.CreatedAt);

            var items = await queryable
                .Skip((query.PageIndex - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(r => r.ToRegistrationListResponse())
                .ToListAsync();

            var result = new PagedResult<RegistrationListResponse>
            {
                Items = items,
                TotalCount = totalCount,
                PageIndex = query.PageIndex,
                PageSize = query.PageSize
            };

            return ApiResponse<PagedResult<RegistrationListResponse>>.Ok(result);
        }

        /// <summary>
        /// 获取我的报名列表
        /// </summary>
        public async Task<ApiResponse<PagedResult<RegistrationListResponse>>> GetMyRegistrationsAsync(
            int userId, PagingQuery query, int? status = null)
        {
            var queryable = _context.Registrations
                .Include(r => r.User)
                .Include(r => r.Competition)
                .Include(r => r.TeamMembers)
                .Where(r => r.UserId == userId || 
                    r.TeamMembers.Any(tm => tm.UserId == userId))
                .AsQueryable();

            if (status.HasValue)
            {
                queryable = queryable.Where(r => r.Status == status.Value);
            }

            if (!string.IsNullOrEmpty(query.Keyword))
            {
                queryable = queryable.Where(r => 
                    r.Competition!.Title.Contains(query.Keyword) ||
                    r.TeamName!.Contains(query.Keyword));
            }

            var totalCount = await queryable.CountAsync();

            queryable = queryable.OrderByDescending(r => r.CreatedAt);

            var items = await queryable
                .Skip((query.PageIndex - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(r => r.ToRegistrationListResponse())
                .ToListAsync();

            var result = new PagedResult<RegistrationListResponse>
            {
                Items = items,
                TotalCount = totalCount,
                PageIndex = query.PageIndex,
                PageSize = query.PageSize
            };

            return ApiResponse<PagedResult<RegistrationListResponse>>.Ok(result);
        }

        /// <summary>
        /// 获取报名详情
        /// </summary>
        public async Task<ApiResponse<RegistrationDetailResponse>> GetByIdAsync(
            int registrationId, int? userId = null)
        {
            var registration = await _context.Registrations
                .Include(r => r.Competition)
                .Include(r => r.User)
                .Include(r => r.ReviewedBy)
                .Include(r => r.TeamMembers)
                    .ThenInclude(tm => tm.User)
                .Include(r => r.Works)
                .FirstOrDefaultAsync(r => r.Id == registrationId);

            if (registration == null)
            {
                return ApiResponse<RegistrationDetailResponse>.Fail("报名记录不存在", 404);
            }

            if (userId.HasValue)
            {
                var isOwner = registration.UserId == userId.Value ||
                    registration.TeamMembers.Any(tm => tm.UserId == userId.Value);

                var isOrganizer = await _authService.VerifyCompetitionOrganizerAsync(
                    userId.Value, registration.CompetitionId);

                var isAdmin = await _authService.VerifyRoleAsync(userId.Value, SystemRoles.Admin);

                if (!isOwner && !isOrganizer && !isAdmin)
                {
                    return ApiResponse<RegistrationDetailResponse>.Fail("没有权限查看", 403);
                }
            }

            var response = MapToRegistrationDetailResponse(registration);
            return ApiResponse<RegistrationDetailResponse>.Ok(response);
        }

        /// <summary>
        /// 检查用户是否已报名
        /// </summary>
        public async Task<ApiResponse<bool>> HasRegisteredAsync(int competitionId, int userId)
        {
            var hasRegistered = await _context.Registrations
                .AnyAsync(r => 
                    r.CompetitionId == competitionId && 
                    r.Status != (int)RegistrationStatus.Cancelled &&
                    (r.UserId == userId || 
                     r.TeamMembers.Any(tm => tm.UserId == userId)));

            return ApiResponse<bool>.Ok(hasRegistered);
        }

        #endregion

        #region 团队管理

        /// <summary>
        /// 添加团队成员
        /// </summary>
        public async Task<ApiResponse<bool>> AddTeamMembersAsync(
            int registrationId, List<int> userIds, int leaderId)
        {
            var registration = await _context.Registrations
                .Include(r => r.Competition)
                .Include(r => r.TeamMembers)
                .FirstOrDefaultAsync(r => r.Id == registrationId);

            if (registration == null)
            {
                return ApiResponse<bool>.Fail("报名记录不存在", 404);
            }

            if (registration.Status == (int)RegistrationStatus.Cancelled)
            {
                return ApiResponse<bool>.Fail("报名已取消", 400);
            }

            var isLeader = registration.UserId == leaderId ||
                registration.TeamMembers.Any(tm => tm.UserId == leaderId && tm.IsLeader);

            if (!isLeader)
            {
                return ApiResponse<bool>.Fail("只有队长可以添加成员", 403);
            }

            var currentMemberCount = registration.TeamMembers.Count;
            var maxTeamSize = registration.Competition?.MaxTeamSize ?? 5;

            if (currentMemberCount + userIds.Count > maxTeamSize)
            {
                return ApiResponse<bool>.Fail(
                    $"团队人数不能超过{maxTeamSize}人，当前已有{currentMemberCount}人", 400);
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                foreach (var userId in userIds)
                {
                    var user = await _context.Users.FindAsync(userId);
                    if (user == null)
                    {
                        await transaction.RollbackAsync();
                        return ApiResponse<bool>.Fail($"用户ID {userId} 不存在", 404);
                    }

                    var alreadyRegistered = await _context.Registrations
                        .AnyAsync(r => 
                            r.CompetitionId == registration.CompetitionId && 
                            r.Status != (int)RegistrationStatus.Cancelled &&
                            (r.UserId == userId || 
                             r.TeamMembers.Any(tm => tm.UserId == userId)));

                    if (alreadyRegistered)
                    {
                        await transaction.RollbackAsync();
                        return ApiResponse<bool>.Fail($"用户 {user.RealName} 已报名该赛事", 400);
                    }

                    var teamMember = new TeamMember
                    {
                        RegistrationId = registrationId,
                        UserId = userId,
                        IsLeader = false,
                        CreatedAt = DateTime.Now
                    };

                    _context.TeamMembers.Add(teamMember);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return ApiResponse<bool>.Ok(true, $"成功添加{userIds.Count}名成员");
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        /// <summary>
        /// 移除团队成员
        /// </summary>
        public async Task<ApiResponse<bool>> RemoveTeamMemberAsync(
            int registrationId, int teamMemberId, int leaderId)
        {
            var registration = await _context.Registrations
                .Include(r => r.TeamMembers)
                .FirstOrDefaultAsync(r => r.Id == registrationId);

            if (registration == null)
            {
                return ApiResponse<bool>.Fail("报名记录不存在", 404);
            }

            if (registration.Status == (int)RegistrationStatus.Cancelled)
            {
                return ApiResponse<bool>.Fail("报名已取消", 400);
            }

            var isLeader = registration.UserId == leaderId ||
                registration.TeamMembers.Any(tm => tm.UserId == leaderId && tm.IsLeader);

            if (!isLeader)
            {
                return ApiResponse<bool>.Fail("只有队长可以移除成员", 403);
            }

            var teamMember = await _context.TeamMembers.FindAsync(teamMemberId);
            if (teamMember == null || teamMember.RegistrationId != registrationId)
            {
                return ApiResponse<bool>.Fail("团队成员不存在", 404);
            }

            if (teamMember.IsLeader)
            {
                return ApiResponse<bool>.Fail("不能移除队长", 400);
            }

            _context.TeamMembers.Remove(teamMember);
            await _context.SaveChangesAsync();

            return ApiResponse<bool>.Ok(true, "成员已移除");
        }

        #endregion

        #region 私有方法

        /// <summary>
        /// 映射报名实体到详情响应
        /// </summary>
        private static RegistrationDetailResponse MapToRegistrationDetailResponse(Registration registration)
        {
            return new RegistrationDetailResponse
            {
                Id = registration.Id,
                Competition = registration.Competition?.ToCompetitionListResponse(),
                User = registration.User?.ToUserInfoResponse(),
                TeamName = registration.TeamName,
                Status = registration.Status,
                StatusName = ((RegistrationStatus)registration.Status).GetStatusName(),
                ReviewedBy = registration.ReviewedBy?.ToUserInfoResponse(),
                ReviewComment = registration.ReviewComment,
                ReviewedAt = registration.ReviewedAt,
                TeamMembers = registration.TeamMembers
                    .Select(tm => tm.ToTeamMemberResponse())
                    .ToList(),
                Works = registration.Works
                    .Select(w => w.ToWorkListResponse())
                    .ToList(),
                CreatedAt = registration.CreatedAt
            };
        }

        #endregion
    }
}
