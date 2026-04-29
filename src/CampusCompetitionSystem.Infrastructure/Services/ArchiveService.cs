using Microsoft.EntityFrameworkCore;
using CampusCompetitionSystem.Core.DTOs;
using CampusCompetitionSystem.Core.Entities;
using CampusCompetitionSystem.Core.Extensions;
using CampusCompetitionSystem.Core.Interfaces;
using CampusCompetitionSystem.Infrastructure.Data;

namespace CampusCompetitionSystem.Infrastructure.Services
{
    /// <summary>
    /// 归档服务实现
    /// </summary>
    public class ArchiveService : IArchiveService
    {
        private readonly AppDbContext _context;
        private readonly IAuthService _authService;
        private readonly ILogger<ArchiveService> _logger;

        public ArchiveService(
            AppDbContext context,
            IAuthService authService,
            ILogger<ArchiveService> logger)
        {
            _context = context;
            _authService = authService;
            _logger = logger;
        }

        #region 赛事归档

        /// <summary>
        /// 归档赛事
        /// </summary>
        public async Task<ApiResponse<bool>> ArchiveCompetitionAsync(int competitionId, int userId)
        {
            var isAdmin = await _authService.VerifyRoleAsync(userId, SystemRoles.Admin);
            var isOrganizer = await _authService.VerifyCompetitionOrganizerAsync(userId, competitionId);

            if (!isAdmin && !isOrganizer)
            {
                return ApiResponse<bool>.Fail("没有权限归档该赛事", 403);
            }

            var competition = await _context.Competitions
                .Include(c => c.Works)
                    .ThenInclude(w => w.Status)
                .FirstOrDefaultAsync(c => c.Id == competitionId);

            if (competition == null)
            {
                return ApiResponse<bool>.Fail("赛事不存在", 404);
            }

            if (competition.Status != (int)CompetitionStatus.Completed)
            {
                return ApiResponse<bool>.Fail("只有已结束的赛事才能归档", 400);
            }

            foreach (var work in competition.Works)
            {
                work.Status = (int)WorkStatus.Archived;
            }

            await _context.SaveChangesAsync();

            _logger.LogInformation("用户 {UserId} 归档赛事 {CompetitionId}", userId, competitionId);

            return ApiResponse<bool>.Ok(true, "赛事归档成功");
        }

        /// <summary>
        /// 取消归档
        /// </summary>
        public async Task<ApiResponse<bool>> UnarchiveCompetitionAsync(int competitionId, int userId)
        {
            var isAdmin = await _authService.VerifyRoleAsync(userId, SystemRoles.Admin);
            if (!isAdmin)
            {
                return ApiResponse<bool>.Fail("只有管理员可以取消归档", 403);
            }

            var competition = await _context.Competitions
                .Include(c => c.Works)
                .FirstOrDefaultAsync(c => c.Id == competitionId);

            if (competition == null)
            {
                return ApiResponse<bool>.Fail("赛事不存在", 404);
            }

            foreach (var work in competition.Works)
            {
                if (work.Status == (int)WorkStatus.Archived)
                {
                    work.Status = (int)WorkStatus.Reviewed;
                }
            }

            await _context.SaveChangesAsync();

            return ApiResponse<bool>.Ok(true, "赛事已取消归档");
        }

        #endregion

        #region 归档查询

        /// <summary>
        /// 获取已归档的赛事列表
        /// </summary>
        public async Task<ApiResponse<PagedResult<ArchivedCompetitionResponse>>> GetArchivedCompetitionsAsync(
            PagingQuery query, int? year = null, string? category = null, string? level = null)
        {
            var queryable = _context.Competitions
                .Include(c => c.Works)
                    .ThenInclude(w => w.AwardRecord)
                        .ThenInclude(a => a!.AwardSetting)
                .Include(c => c.Works)
                    .ThenInclude(w => w.Registration)
                        .ThenInclude(r => r!.User)
                .Where(c => c.Status == (int)CompetitionStatus.Completed)
                .AsQueryable();

            if (year.HasValue)
            {
                queryable = queryable.Where(c => 
                    c.ResultPublishTime.HasValue && 
                    c.ResultPublishTime.Value.Year == year.Value);
            }

            if (!string.IsNullOrEmpty(category))
            {
                queryable = queryable.Where(c => c.Category == category);
            }

            if (!string.IsNullOrEmpty(level))
            {
                queryable = queryable.Where(c => c.Level == level);
            }

            if (!string.IsNullOrEmpty(query.Keyword))
            {
                queryable = queryable.Where(c => 
                    c.Title.Contains(query.Keyword) ||
                    c.Description!.Contains(query.Keyword) ||
                    c.Category!.Contains(query.Keyword));
            }

            var totalCount = await queryable.CountAsync();

            queryable = queryable
                .OrderByDescending(c => c.ResultPublishTime)
                .ThenByDescending(c => c.CreatedAt);

            var competitions = await queryable
                .Skip((query.PageIndex - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

            var items = competitions.Select(c => new ArchivedCompetitionResponse
            {
                Id = c.Id,
                Title = c.Title,
                Description = c.Description,
                CoverImageUrl = c.CoverImageUrl,
                Category = c.Category,
                Level = c.Level,
                RegistrationCount = c.Registrations?.Count ?? 0,
                WorkCount = c.Works?.Count ?? 0,
                ResultPublishTime = c.ResultPublishTime,
                AwardedWorks = c.Works?
                    .Where(w => w.AwardRecord != null)
                    .Select(w => new AwardedWorkSummary
                    {
                        WorkId = w.Id,
                        Title = w.Title,
                        AuthorName = w.Registration?.TeamName ?? 
                                    w.Registration?.User?.RealName ?? string.Empty,
                        AwardName = w.AwardRecord?.AwardSetting?.AwardName ?? string.Empty,
                        AwardLevel = w.AwardRecord?.AwardSetting?.AwardLevel ?? 999,
                        FinalScore = w.AwardRecord?.FinalScore ?? 0
                    })
                    .OrderBy(w => w.AwardLevel)
                    .ToList() ?? new List<AwardedWorkSummary>()
            }).ToList();

            var result = new PagedResult<ArchivedCompetitionResponse>
            {
                Items = items,
                TotalCount = totalCount,
                PageIndex = query.PageIndex,
                PageSize = query.PageSize
            };

            return ApiResponse<PagedResult<ArchivedCompetitionResponse>>.Ok(result);
        }

        /// <summary>
        /// 获取归档赛事详情
        /// </summary>
        public async Task<ApiResponse<ArchivedCompetitionResponse>> GetArchivedCompetitionAsync(
            int competitionId)
        {
            var competition = await _context.Competitions
                .Include(c => c.Registrations)
                .Include(c => c.Works)
                    .ThenInclude(w => w.AwardRecord)
                        .ThenInclude(a => a!.AwardSetting)
                .Include(c => c.Works)
                    .ThenInclude(w => w.Registration)
                        .ThenInclude(r => r!.User)
                .Include(c => c.Works)
                    .ThenInclude(w => w.Registration)
                        .ThenInclude(r => r!.TeamMembers)
                            .ThenInclude(tm => tm.User)
                .FirstOrDefaultAsync(c => c.Id == competitionId);

            if (competition == null)
            {
                return ApiResponse<ArchivedCompetitionResponse>.Fail("赛事不存在", 404);
            }

            if (competition.Status != (int)CompetitionStatus.Completed)
            {
                return ApiResponse<ArchivedCompetitionResponse>.Fail("该赛事尚未归档", 404);
            }

            var response = new ArchivedCompetitionResponse
            {
                Id = competition.Id,
                Title = competition.Title,
                Description = competition.Description,
                CoverImageUrl = competition.CoverImageUrl,
                Category = competition.Category,
                Level = competition.Level,
                RegistrationCount = competition.Registrations?.Count ?? 0,
                WorkCount = competition.Works?.Count ?? 0,
                ResultPublishTime = competition.ResultPublishTime,
                AwardedWorks = competition.Works?
                    .Where(w => w.AwardRecord != null)
                    .Select(w => new AwardedWorkSummary
                    {
                        WorkId = w.Id,
                        Title = w.Title,
                        AuthorName = w.Registration?.TeamName ?? 
                                    w.Registration?.User?.RealName ?? string.Empty,
                        AwardName = w.AwardRecord?.AwardSetting?.AwardName ?? string.Empty,
                        AwardLevel = w.AwardRecord?.AwardSetting?.AwardLevel ?? 999,
                        FinalScore = w.AwardRecord?.FinalScore ?? 0
                    })
                    .OrderBy(w => w.AwardLevel)
                    .ToList() ?? new List<AwardedWorkSummary>()
            };

            return ApiResponse<ArchivedCompetitionResponse>.Ok(response);
        }

        /// <summary>
        /// 获取归档作品详情
        /// </summary>
        public async Task<ApiResponse<ArchivedWorkDetailResponse>> GetArchivedWorkAsync(int workId)
        {
            var work = await _context.Works
                .Include(w => w.Competition)
                .Include(w => w.Registration)
                    .ThenInclude(r => r!.User)
                .Include(w => w.Registration)
                    .ThenInclude(r => r!.TeamMembers)
                        .ThenInclude(tm => tm.User)
                .Include(w => w.WorkFiles)
                .Include(w => w.FinalScore)
                .Include(w => w.AwardRecord)
                    .ThenInclude(a => a!.AwardSetting)
                .FirstOrDefaultAsync(w => w.Id == workId);

            if (work == null)
            {
                return ApiResponse<ArchivedWorkDetailResponse>.Fail("作品不存在", 404);
            }

            if (work.Status != (int)WorkStatus.Archived && 
                work.Competition?.Status != (int)CompetitionStatus.Completed)
            {
                return ApiResponse<ArchivedWorkDetailResponse>.Fail("该作品尚未归档", 404);
            }

            var authorInfo = new AuthorInfoResponse
            {
                IsTeam = !string.IsNullOrEmpty(work.Registration?.TeamName),
                TeamName = work.Registration?.TeamName,
                Leader = work.Registration?.TeamMembers
                    ?.FirstOrDefault(tm => tm.IsLeader)
                    ?.User?.ToUserInfoResponse() 
                    ?? work.Registration?.User?.ToUserInfoResponse(),
                Members = work.Registration?.TeamMembers?
                    .Select(tm => tm.User?.ToUserInfoResponse())
                    .Where(u => u != null)
                    .ToList() ?? new List<UserInfoResponse>()
            };

            var response = new ArchivedWorkDetailResponse
            {
                Id = work.Id,
                Title = work.Title,
                Description = work.Description,
                DetailContent = work.DetailContent,
                Competition = work.Competition?.ToCompetitionListResponse(),
                Author = authorInfo,
                ScoreResult = work.FinalScore != null ? new WorkScoreResult
                {
                    AverageScore = work.FinalScore.AverageScore,
                    TrimmedAverageScore = work.FinalScore.TrimmedAverageScore,
                    Rank = work.FinalScore.Rank,
                    JudgeCount = work.FinalScore.JudgeCount,
                    MaxScore = work.FinalScore.MaxScore,
                    MinScore = work.FinalScore.MinScore
                } : null,
                AwardResult = work.AwardRecord != null ? new WorkAwardResult
                {
                    AwardName = work.AwardRecord.AwardSetting?.AwardName ?? string.Empty,
                    AwardLevel = work.AwardRecord.AwardSetting?.AwardLevel ?? 999,
                    FinalRank = work.AwardRecord.FinalRank,
                    FinalScore = work.AwardRecord.FinalScore,
                    CertificateNumber = work.AwardRecord.CertificateNumber,
                    IsPublished = work.AwardRecord.IsPublished
                } : null,
                Files = work.WorkFiles?.Select(f => f.ToWorkFileResponse()).ToList() 
                    ?? new List<WorkFileResponse>(),
                SubmittedAt = work.SubmittedAt
            };

            return ApiResponse<ArchivedWorkDetailResponse>.Ok(response);
        }

        /// <summary>
        /// 搜索归档赛事
        /// </summary>
        public async Task<ApiResponse<PagedResult<ArchivedCompetitionResponse>>> SearchArchivedCompetitionsAsync(
            string keyword, PagingQuery query)
        {
            var queryable = _context.Competitions
                .Include(c => c.Works)
                    .ThenInclude(w => w.AwardRecord)
                        .ThenInclude(a => a!.AwardSetting)
                .Where(c => c.Status == (int)CompetitionStatus.Completed)
                .AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                queryable = queryable.Where(c => 
                    c.Title.Contains(keyword) ||
                    c.Description!.Contains(keyword) ||
                    c.Category!.Contains(keyword) ||
                    c.Level!.Contains(keyword));
            }

            var totalCount = await queryable.CountAsync();

            queryable = queryable
                .OrderByDescending(c => c.ResultPublishTime)
                .ThenByDescending(c => c.CreatedAt);

            var competitions = await queryable
                .Skip((query.PageIndex - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

            var items = competitions.Select(c => new ArchivedCompetitionResponse
            {
                Id = c.Id,
                Title = c.Title,
                Description = c.Description,
                CoverImageUrl = c.CoverImageUrl,
                Category = c.Category,
                Level = c.Level,
                RegistrationCount = c.Registrations?.Count ?? 0,
                WorkCount = c.Works?.Count ?? 0,
                ResultPublishTime = c.ResultPublishTime,
                AwardedWorks = c.Works?
                    .Where(w => w.AwardRecord != null)
                    .Select(w => new AwardedWorkSummary
                    {
                        WorkId = w.Id,
                        Title = w.Title,
                        AuthorName = w.Registration?.TeamName ?? 
                                    w.Registration?.User?.RealName ?? string.Empty,
                        AwardName = w.AwardRecord?.AwardSetting?.AwardName ?? string.Empty,
                        AwardLevel = w.AwardRecord?.AwardSetting?.AwardLevel ?? 999,
                        FinalScore = w.AwardRecord?.FinalScore ?? 0
                    })
                    .OrderBy(w => w.AwardLevel)
                    .ToList() ?? new List<AwardedWorkSummary>()
            }).ToList();

            var result = new PagedResult<ArchivedCompetitionResponse>
            {
                Items = items,
                TotalCount = totalCount,
                PageIndex = query.PageIndex,
                PageSize = query.PageSize
            };

            return ApiResponse<PagedResult<ArchivedCompetitionResponse>>.Ok(result);
        }

        #endregion

        #region 统计信息

        /// <summary>
        /// 获取归档统计信息
        /// </summary>
        public async Task<ApiResponse<ArchiveStatistics>> GetArchiveStatisticsAsync()
        {
            var completedCompetitions = await _context.Competitions
                .CountAsync(c => c.Status == (int)CompetitionStatus.Completed);

            var archivedWorks = await _context.Works
                .CountAsync(w => w.Status == (int)WorkStatus.Archived);

            var totalParticipants = await _context.Registrations
                .CountAsync(r => r.Status == (int)RegistrationStatus.Approved);

            var awardedWorks = await _context.AwardRecords
                .CountAsync(a => a.IsPublished);

            var statistics = new ArchiveStatistics
            {
                TotalCompetitions = await _context.Competitions.CountAsync(),
                ArchivedCompetitions = completedCompetitions,
                TotalParticipants = totalParticipants,
                TotalWorks = await _context.Works.CountAsync(),
                AwardedWorks = awardedWorks
            };

            return ApiResponse<ArchiveStatistics>.Ok(statistics);
        }

        /// <summary>
        /// 获取各年份赛事数量
        /// </summary>
        public async Task<ApiResponse<List<YearlyStatistics>>> GetYearlyStatisticsAsync()
        {
            var competitions = await _context.Competitions
                .Where(c => c.Status == (int)CompetitionStatus.Completed && 
                    c.ResultPublishTime.HasValue)
                .Include(c => c.Registrations)
                .Include(c => c.Works)
                .ToListAsync();

            var yearlyStats = competitions
                .GroupBy(c => c.ResultPublishTime!.Value.Year)
                .Select(g => new YearlyStatistics
                {
                    Year = g.Key,
                    CompetitionCount = g.Count(),
                    ParticipantCount = g.Sum(c => c.Registrations?.Count(r => 
                        r.Status == (int)RegistrationStatus.Approved) ?? 0),
                    WorkCount = g.Sum(c => c.Works?.Count ?? 0)
                })
                .OrderByDescending(s => s.Year)
                .ToList();

            return ApiResponse<List<YearlyStatistics>>.Ok(yearlyStats);
        }

        #endregion
    }
}
