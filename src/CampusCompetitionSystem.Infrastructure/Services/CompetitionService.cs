using Microsoft.EntityFrameworkCore;
using CampusCompetitionSystem.Core.DTOs;
using CampusCompetitionSystem.Core.Entities;
using CampusCompetitionSystem.Core.Extensions;
using CampusCompetitionSystem.Core.Interfaces;
using CampusCompetitionSystem.Infrastructure.Data;

namespace CampusCompetitionSystem.Infrastructure.Services
{
    /// <summary>
    /// 赛事服务实现
    /// </summary>
    public class CompetitionService : ICompetitionService
    {
        private readonly AppDbContext _context;
        private readonly IAuthService _authService;

        public CompetitionService(AppDbContext context, IAuthService authService)
        {
            _context = context;
            _authService = authService;
        }

        #region 赛事管理

        /// <summary>
        /// 创建赛事
        /// </summary>
        public async Task<ApiResponse<CompetitionDetailResponse>> CreateAsync(
            CreateCompetitionRequest request, int organizerId)
        {
            var user = await _context.Users.FindAsync(organizerId);
            if (user == null)
            {
                return ApiResponse<CompetitionDetailResponse>.Fail("用户不存在", 404);
            }

            if (!await _authService.VerifyRoleAsync(organizerId, SystemRoles.Organizer))
            {
                return ApiResponse<CompetitionDetailResponse>.Fail("没有创建赛事的权限", 403);
            }

            var competition = new Competition
            {
                Title = request.Title,
                Description = request.Description,
                DetailContent = request.DetailContent,
                CoverImageUrl = request.CoverImageUrl,
                Category = request.Category,
                Level = request.Level,
                OrganizerId = organizerId,
                RegistrationStartTime = request.RegistrationStartTime,
                RegistrationEndTime = request.RegistrationEndTime,
                SubmissionStartTime = request.SubmissionStartTime,
                SubmissionEndTime = request.SubmissionEndTime,
                ReviewStartTime = request.ReviewStartTime,
                ReviewEndTime = request.ReviewEndTime,
                MaxParticipants = request.MaxParticipants,
                MaxWorksPerUser = request.MaxWorksPerUser,
                IsTeamCompetition = request.IsTeamCompetition,
                MaxTeamSize = request.MaxTeamSize,
                EnableBlindReview = request.EnableBlindReview,
                EnableSubItemScoring = request.EnableSubItemScoring,
                Status = (int)CompetitionStatus.Draft,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            _context.Competitions.Add(competition);
            await _context.SaveChangesAsync();

            await _context.Entry(competition)
                .Reference(c => c.Organizer)
                .LoadAsync();

            var response = competition.ToCompetitionDetailResponse();
            return ApiResponse<CompetitionDetailResponse>.Ok(response, "赛事创建成功");
        }

        /// <summary>
        /// 更新赛事
        /// </summary>
        public async Task<ApiResponse<CompetitionDetailResponse>> UpdateAsync(
            int competitionId, UpdateCompetitionRequest request, int userId)
        {
            var competition = await _context.Competitions
                .Include(c => c.Organizer)
                .FirstOrDefaultAsync(c => c.Id == competitionId);

            if (competition == null)
            {
                return ApiResponse<CompetitionDetailResponse>.Fail("赛事不存在", 404);
            }

            if (!await _authService.VerifyCompetitionOrganizerAsync(userId, competitionId))
            {
                return ApiResponse<CompetitionDetailResponse>.Fail("没有修改赛事的权限", 403);
            }

            if (!string.IsNullOrEmpty(request.Title))
                competition.Title = request.Title;

            if (request.Description != null)
                competition.Description = request.Description;

            if (request.DetailContent != null)
                competition.DetailContent = request.DetailContent;

            if (request.CoverImageUrl != null)
                competition.CoverImageUrl = request.CoverImageUrl;

            if (request.Category != null)
                competition.Category = request.Category;

            if (request.Level != null)
                competition.Level = request.Level;

            if (request.RegistrationStartTime.HasValue)
                competition.RegistrationStartTime = request.RegistrationStartTime.Value;

            if (request.RegistrationEndTime.HasValue)
                competition.RegistrationEndTime = request.RegistrationEndTime.Value;

            if (request.SubmissionStartTime.HasValue)
                competition.SubmissionStartTime = request.SubmissionStartTime.Value;

            if (request.SubmissionEndTime.HasValue)
                competition.SubmissionEndTime = request.SubmissionEndTime.Value;

            if (request.ReviewStartTime.HasValue)
                competition.ReviewStartTime = request.ReviewStartTime.Value;

            if (request.ReviewEndTime.HasValue)
                competition.ReviewEndTime = request.ReviewEndTime.Value;

            if (request.MaxParticipants.HasValue)
                competition.MaxParticipants = request.MaxParticipants.Value;

            if (request.MaxWorksPerUser.HasValue)
                competition.MaxWorksPerUser = request.MaxWorksPerUser.Value;

            if (request.IsTeamCompetition.HasValue)
                competition.IsTeamCompetition = request.IsTeamCompetition.Value;

            if (request.MaxTeamSize.HasValue)
                competition.MaxTeamSize = request.MaxTeamSize.Value;

            competition.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            var response = competition.ToCompetitionDetailResponse();
            return ApiResponse<CompetitionDetailResponse>.Ok(response, "赛事更新成功");
        }

        /// <summary>
        /// 删除赛事
        /// </summary>
        public async Task<ApiResponse<bool>> DeleteAsync(int competitionId, int userId)
        {
            var competition = await _context.Competitions
                .Include(c => c.Registrations)
                .Include(c => c.Works)
                .FirstOrDefaultAsync(c => c.Id == competitionId);

            if (competition == null)
            {
                return ApiResponse<bool>.Fail("赛事不存在", 404);
            }

            if (!await _authService.VerifyCompetitionOrganizerAsync(userId, competitionId))
            {
                return ApiResponse<bool>.Fail("没有删除赛事的权限", 403);
            }

            if (competition.Status != (int)CompetitionStatus.Draft &&
                competition.Status != (int)CompetitionStatus.Cancelled)
            {
                return ApiResponse<bool>.Fail("只能删除草稿或已取消的赛事", 400);
            }

            if (competition.Registrations.Any() || competition.Works.Any())
            {
                return ApiResponse<bool>.Fail("赛事已有报名或作品，无法删除", 400);
            }

            _context.Competitions.Remove(competition);
            await _context.SaveChangesAsync();

            return ApiResponse<bool>.Ok(true, "赛事删除成功");
        }

        /// <summary>
        /// 发布赛事
        /// </summary>
        public async Task<ApiResponse<bool>> PublishAsync(int competitionId, int userId)
        {
            var competition = await _context.Competitions.FindAsync(competitionId);

            if (competition == null)
            {
                return ApiResponse<bool>.Fail("赛事不存在", 404);
            }

            if (!await _authService.VerifyCompetitionOrganizerAsync(userId, competitionId))
            {
                return ApiResponse<bool>.Fail("没有发布赛事的权限", 403);
            }

            if (competition.Status != (int)CompetitionStatus.Draft)
            {
                return ApiResponse<bool>.Fail("只能发布草稿状态的赛事", 400);
            }

            var now = DateTime.Now;
            var newStatus = DetermineCompetitionStatus(competition, now);
            competition.Status = (int)newStatus;
            competition.UpdatedAt = now;

            await _context.SaveChangesAsync();

            return ApiResponse<bool>.Ok(true, "赛事发布成功");
        }

        /// <summary>
        /// 取消赛事
        /// </summary>
        public async Task<ApiResponse<bool>> CancelAsync(int competitionId, int userId)
        {
            var competition = await _context.Competitions.FindAsync(competitionId);

            if (competition == null)
            {
                return ApiResponse<bool>.Fail("赛事不存在", 404);
            }

            if (!await _authService.VerifyCompetitionOrganizerAsync(userId, competitionId))
            {
                return ApiResponse<bool>.Fail("没有取消赛事的权限", 403);
            }

            if (competition.Status == (int)CompetitionStatus.Completed ||
                competition.Status == (int)CompetitionStatus.Cancelled)
            {
                return ApiResponse<bool>.Fail("该赛事无法取消", 400);
            }

            competition.Status = (int)CompetitionStatus.Cancelled;
            competition.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return ApiResponse<bool>.Ok(true, "赛事已取消");
        }

        #endregion

        #region 赛事查询

        /// <summary>
        /// 获取赛事列表（分页）
        /// </summary>
        public async Task<ApiResponse<PagedResult<CompetitionListResponse>>> GetListAsync(
            PagingQuery query, int? status = null, string? category = null)
        {
            var queryable = _context.Competitions
                .Include(c => c.Organizer)
                .AsQueryable();

            if (status.HasValue)
            {
                queryable = queryable.Where(c => c.Status == status.Value);
            }
            else
            {
                queryable = queryable.Where(c => c.Status != (int)CompetitionStatus.Draft);
            }

            if (!string.IsNullOrEmpty(category))
            {
                queryable = queryable.Where(c => c.Category == category);
            }

            if (!string.IsNullOrEmpty(query.Keyword))
            {
                queryable = queryable.Where(c => 
                    c.Title.Contains(query.Keyword) || 
                    c.Description.Contains(query.Keyword));
            }

            var totalCount = await queryable.CountAsync();

            if (!string.IsNullOrEmpty(query.SortField))
            {
                queryable = query.SortAscending 
                    ? queryable.OrderBy(e => EF.Property<object>(e, query.SortField))
                    : queryable.OrderByDescending(e => EF.Property<object>(e, query.SortField));
            }
            else
            {
                queryable = queryable.OrderByDescending(c => c.CreatedAt);
            }

            var items = await queryable
                .Skip((query.PageIndex - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(c => c.ToCompetitionListResponse())
                .ToListAsync();

            var result = new PagedResult<CompetitionListResponse>
            {
                Items = items,
                TotalCount = totalCount,
                PageIndex = query.PageIndex,
                PageSize = query.PageSize
            };

            return ApiResponse<PagedResult<CompetitionListResponse>>.Ok(result);
        }

        /// <summary>
        /// 获取我组织的赛事列表
        /// </summary>
        public async Task<ApiResponse<PagedResult<CompetitionListResponse>>> GetMyOrganizedAsync(
            int organizerId, PagingQuery query)
        {
            var queryable = _context.Competitions
                .Include(c => c.Organizer)
                .Where(c => c.OrganizerId == organizerId)
                .AsQueryable();

            if (!string.IsNullOrEmpty(query.Keyword))
            {
                queryable = queryable.Where(c => 
                    c.Title.Contains(query.Keyword) || 
                    c.Description.Contains(query.Keyword));
            }

            var totalCount = await queryable.CountAsync();

            queryable = queryable.OrderByDescending(c => c.CreatedAt);

            var items = await queryable
                .Skip((query.PageIndex - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(c => c.ToCompetitionListResponse())
                .ToListAsync();

            var result = new PagedResult<CompetitionListResponse>
            {
                Items = items,
                TotalCount = totalCount,
                PageIndex = query.PageIndex,
                PageSize = query.PageSize
            };

            return ApiResponse<PagedResult<CompetitionListResponse>>.Ok(result);
        }

        /// <summary>
        /// 获取赛事详情
        /// </summary>
        public async Task<ApiResponse<CompetitionDetailResponse>> GetByIdAsync(
            int competitionId, int? userId = null)
        {
            var competition = await _context.Competitions
                .Include(c => c.Organizer)
                .Include(c => c.Registrations)
                .Include(c => c.Works)
                .Include(c => c.JudgeGroups)
                    .ThenInclude(g => g.Members)
                .FirstOrDefaultAsync(c => c.Id == competitionId);

            if (competition == null)
            {
                return ApiResponse<CompetitionDetailResponse>.Fail("赛事不存在", 404);
            }

            if (competition.Status == (int)CompetitionStatus.Draft)
            {
                if (userId == null || 
                    !await _authService.VerifyCompetitionOrganizerAsync(userId.Value, competitionId))
                {
                    return ApiResponse<CompetitionDetailResponse>.Fail("赛事不存在或未发布", 404);
                }
            }

            var response = competition.ToCompetitionDetailResponse();
            return ApiResponse<CompetitionDetailResponse>.Ok(response);
        }

        #endregion

        #region 评分标准管理

        /// <summary>
        /// 添加评分标准
        /// </summary>
        public async Task<ApiResponse<ScoringCriterionResponse>> AddScoringCriterionAsync(
            CreateScoringCriterionRequest request, int userId)
        {
            if (!await _authService.VerifyCompetitionOrganizerAsync(userId, request.CompetitionId))
            {
                return ApiResponse<ScoringCriterionResponse>.Fail("没有权限添加评分标准", 403);
            }

            var competition = await _context.Competitions.FindAsync(request.CompetitionId);
            if (competition == null)
            {
                return ApiResponse<ScoringCriterionResponse>.Fail("赛事不存在", 404);
            }

            var existingCriteria = await _context.ScoringCriteria
                .Where(c => c.CompetitionId == request.CompetitionId && c.IsEnabled)
                .SumAsync(c => c.Weight);

            if (existingCriteria + request.Weight > 100)
            {
                return ApiResponse<ScoringCriterionResponse>.Fail(
                    $"评分标准权重之和不能超过100%，当前已使用{existingCriteria}%", 400);
            }

            var criterion = new ScoringCriterion
            {
                CompetitionId = request.CompetitionId,
                ItemName = request.ItemName,
                Description = request.Description,
                Weight = request.Weight,
                MaxScore = request.MaxScore,
                SortOrder = request.SortOrder,
                IsEnabled = true,
                CreatedAt = DateTime.Now
            };

            _context.ScoringCriteria.Add(criterion);
            await _context.SaveChangesAsync();

            var response = criterion.ToScoringCriterionResponse();
            return ApiResponse<ScoringCriterionResponse>.Ok(response, "评分标准添加成功");
        }

        /// <summary>
        /// 更新评分标准
        /// </summary>
        public async Task<ApiResponse<ScoringCriterionResponse>> UpdateScoringCriterionAsync(
            int criterionId, CreateScoringCriterionRequest request, int userId)
        {
            var criterion = await _context.ScoringCriteria.FindAsync(criterionId);
            if (criterion == null)
            {
                return ApiResponse<ScoringCriterionResponse>.Fail("评分标准不存在", 404);
            }

            if (!await _authService.VerifyCompetitionOrganizerAsync(userId, criterion.CompetitionId))
            {
                return ApiResponse<ScoringCriterionResponse>.Fail("没有权限修改评分标准", 403);
            }

            criterion.ItemName = request.ItemName;
            criterion.Description = request.Description;
            criterion.Weight = request.Weight;
            criterion.MaxScore = request.MaxScore;
            criterion.SortOrder = request.SortOrder;

            await _context.SaveChangesAsync();

            var response = criterion.ToScoringCriterionResponse();
            return ApiResponse<ScoringCriterionResponse>.Ok(response, "评分标准更新成功");
        }

        /// <summary>
        /// 删除评分标准
        /// </summary>
        public async Task<ApiResponse<bool>> DeleteScoringCriterionAsync(int criterionId, int userId)
        {
            var criterion = await _context.ScoringCriteria
                .Include(c => c.SubItemScores)
                .FirstOrDefaultAsync(c => c.Id == criterionId);

            if (criterion == null)
            {
                return ApiResponse<bool>.Fail("评分标准不存在", 404);
            }

            if (!await _authService.VerifyCompetitionOrganizerAsync(userId, criterion.CompetitionId))
            {
                return ApiResponse<bool>.Fail("没有权限删除评分标准", 403);
            }

            if (criterion.SubItemScores.Any())
            {
                return ApiResponse<bool>.Fail("该评分标准已有评分记录，无法删除", 400);
            }

            _context.ScoringCriteria.Remove(criterion);
            await _context.SaveChangesAsync();

            return ApiResponse<bool>.Ok(true, "评分标准删除成功");
        }

        /// <summary>
        /// 获取赛事的评分标准列表
        /// </summary>
        public async Task<ApiResponse<List<ScoringCriterionResponse>>> GetScoringCriteriaAsync(int competitionId)
        {
            var criteria = await _context.ScoringCriteria
                .Where(c => c.CompetitionId == competitionId && c.IsEnabled)
                .OrderBy(c => c.SortOrder)
                .ThenBy(c => c.Id)
                .ToListAsync();

            var responses = criteria.Select(c => c.ToScoringCriterionResponse()).ToList();
            return ApiResponse<List<ScoringCriterionResponse>>.Ok(responses);
        }

        #endregion

        #region 状态管理

        /// <summary>
        /// 更新赛事状态（自动根据时间推进）
        /// </summary>
        public async Task<ApiResponse<bool>> UpdateStatusAutomaticallyAsync(int competitionId)
        {
            var competition = await _context.Competitions.FindAsync(competitionId);
            if (competition == null)
            {
                return ApiResponse<bool>.Fail("赛事不存在", 404);
            }

            if (competition.Status == (int)CompetitionStatus.Draft ||
                competition.Status == (int)CompetitionStatus.Cancelled ||
                competition.Status == (int)CompetitionStatus.Completed)
            {
                return ApiResponse<bool>.Ok(true, "赛事状态无需更新");
            }

            var now = DateTime.Now;
            var newStatus = DetermineCompetitionStatus(competition, now);

            if ((int)newStatus != competition.Status)
            {
                competition.Status = (int)newStatus;
                competition.UpdatedAt = now;
                await _context.SaveChangesAsync();

                return ApiResponse<bool>.Ok(true, $"赛事状态已更新为：{newStatus.GetStatusName()}");
            }

            return ApiResponse<bool>.Ok(true, "赛事状态无需更新");
        }

        /// <summary>
        /// 批量更新所有赛事状态
        /// </summary>
        public async Task<ApiResponse<int>> BatchUpdateStatusAsync()
        {
            var competitions = await _context.Competitions
                .Where(c => c.Status != (int)CompetitionStatus.Draft &&
                            c.Status != (int)CompetitionStatus.Cancelled &&
                            c.Status != (int)CompetitionStatus.Completed)
                .ToListAsync();

            var now = DateTime.Now;
            var updateCount = 0;

            foreach (var competition in competitions)
            {
                var newStatus = DetermineCompetitionStatus(competition, now);
                if ((int)newStatus != competition.Status)
                {
                    competition.Status = (int)newStatus;
                    competition.UpdatedAt = now;
                    updateCount++;
                }
            }

            if (updateCount > 0)
            {
                await _context.SaveChangesAsync();
            }

            return ApiResponse<int>.Ok(updateCount, $"已更新{updateCount}个赛事的状态");
        }

        #endregion

        #region 私有方法

        /// <summary>
        /// 根据时间确定赛事状态
        /// </summary>
        private static CompetitionStatus DetermineCompetitionStatus(Competition competition, DateTime now)
        {
            if (now < competition.RegistrationStartTime)
            {
                return CompetitionStatus.Registration;
            }
            else if (now <= competition.RegistrationEndTime)
            {
                return CompetitionStatus.Registration;
            }
            else if (now <= competition.SubmissionEndTime)
            {
                return CompetitionStatus.Submission;
            }
            else if (now <= competition.ReviewEndTime)
            {
                return CompetitionStatus.Reviewing;
            }
            else
            {
                return CompetitionStatus.Completed;
            }
        }

        #endregion
    }
}
