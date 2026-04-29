using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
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
        /// 使用事务保证操作原子性，中途失败全部回滚
        /// </summary>
        public async Task<ApiResponse<bool>> ArchiveCompetitionAsync(int competitionId, int userId)
        {
            var isAdmin = await _authService.VerifyRoleAsync(userId, SystemRoles.Admin);
            var isOrganizer = await _authService.VerifyCompetitionOrganizerAsync(userId, competitionId);

            if (!isAdmin && !isOrganizer)
            {
                return ApiResponse<bool>.Fail("没有权限归档该赛事", 403);
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var competition = await _context.Competitions
                    .Include(c => c.Works)
                    .FirstOrDefaultAsync(c => c.Id == competitionId);

                if (competition == null)
                {
                    await transaction.RollbackAsync();
                    return ApiResponse<bool>.Fail("赛事不存在", 404);
                }

                if (competition.Status != (int)CompetitionStatus.Completed)
                {
                    await transaction.RollbackAsync();
                    return ApiResponse<bool>.Fail("只有已结束的赛事才能归档", 400);
                }

                int archivedCount = 0;
                foreach (var work in competition.Works)
                {
                    if (work.Status != (int)WorkStatus.Archived)
                    {
                        work.StatusBeforeArchive = work.Status;
                        work.Status = (int)WorkStatus.Archived;
                        archivedCount++;
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                _logger.LogInformation(
                    "用户 {UserId} 成功归档赛事 {CompetitionId}，共归档 {ArchivedCount} 个作品",
                    userId, competitionId, archivedCount);

                return ApiResponse<bool>.Ok(true, $"赛事归档成功，共归档 {archivedCount} 个作品");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "归档赛事 {CompetitionId} 时发生错误", competitionId);
                return ApiResponse<bool>.Fail("归档失败：" + ex.Message, 500);
            }
        }

        /// <summary>
        /// 取消归档
        /// 从 StatusBeforeArchive 字段恢复作品原来的状态
        /// </summary>
        public async Task<ApiResponse<bool>> UnarchiveCompetitionAsync(int competitionId, int userId)
        {
            var isAdmin = await _authService.VerifyRoleAsync(userId, SystemRoles.Admin);
            if (!isAdmin)
            {
                return ApiResponse<bool>.Fail("只有管理员可以取消归档", 403);
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var competition = await _context.Competitions
                    .Include(c => c.Works)
                    .FirstOrDefaultAsync(c => c.Id == competitionId);

                if (competition == null)
                {
                    await transaction.RollbackAsync();
                    return ApiResponse<bool>.Fail("赛事不存在", 404);
                }

                int restoredCount = 0;
                foreach (var work in competition.Works)
                {
                    if (work.Status == (int)WorkStatus.Archived)
                    {
                        if (work.StatusBeforeArchive.HasValue)
                        {
                            work.Status = work.StatusBeforeArchive.Value;
                            work.StatusBeforeArchive = null;
                        }
                        else
                        {
                            work.Status = (int)WorkStatus.Reviewed;
                        }
                        restoredCount++;
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                _logger.LogInformation(
                    "用户 {UserId} 成功取消归档赛事 {CompetitionId}，共恢复 {RestoredCount} 个作品",
                    userId, competitionId, restoredCount);

                return ApiResponse<bool>.Ok(true, $"赛事已取消归档，共恢复 {restoredCount} 个作品");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "取消归档赛事 {CompetitionId} 时发生错误", competitionId);
                return ApiResponse<bool>.Fail("取消归档失败：" + ex.Message, 500);
            }
        }

        #endregion

        #region 归档查询

        /// <summary>
        /// 获取已归档的赛事列表
        /// 优化：使用投影查询 + 批量查询获奖信息，避免 N+1 查询问题
        /// </summary>
        public async Task<ApiResponse<PagedResult<ArchivedCompetitionResponse>>> GetArchivedCompetitionsAsync(
            PagingQuery query, int? year = null, string? category = null, string? level = null)
        {
            var queryable = _context.Competitions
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
                    (c.Description != null && c.Description.Contains(query.Keyword)) ||
                    (c.Category != null && c.Category.Contains(query.Keyword)));
            }

            var totalCount = await queryable.CountAsync();

            queryable = queryable
                .OrderByDescending(c => c.ResultPublishTime)
                .ThenByDescending(c => c.CreatedAt);

            var pagedCompetitions = await queryable
                .Skip((query.PageIndex - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(c => new 
                {
                    c.Id,
                    c.Title,
                    c.Description,
                    c.CoverImageUrl,
                    c.Category,
                    c.Level,
                    c.ResultPublishTime
                })
                .ToListAsync();

            var competitionIds = pagedCompetitions.Select(c => c.Id).ToList();

            var registrationCounts = await _context.Registrations
                .Where(r => competitionIds.Contains(r.CompetitionId))
                .GroupBy(r => r.CompetitionId)
                .Select(g => new { CompetitionId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.CompetitionId, x => x.Count);

            var workCounts = await _context.Works
                .Where(w => competitionIds.Contains(w.CompetitionId))
                .GroupBy(w => w.CompetitionId)
                .Select(g => new { CompetitionId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.CompetitionId, x => x.Count);

            var awardedWorksDict = await _context.AwardRecords
                .Include(ar => ar.AwardSetting)
                .Include(ar => ar.Work)
                    .ThenInclude(w => w.Registration)
                        .ThenInclude(r => r.User)
                .Where(ar => competitionIds.Contains(ar.Work.CompetitionId))
                .GroupBy(ar => ar.Work.CompetitionId)
                .ToDictionaryAsync(
                    g => g.Key,
                    g => g.Select(ar => new AwardedWorkSummary
                    {
                        WorkId = ar.WorkId,
                        Title = ar.Work.Title,
                        AuthorName = ar.Work.Registration.TeamName ?? ar.Work.Registration.User.RealName,
                        AwardName = ar.AwardSetting.AwardName,
                        AwardLevel = ar.AwardSetting.AwardLevel,
                        FinalScore = ar.FinalScore
                    })
                    .OrderBy(aw => aw.AwardLevel)
                    .ToList()
                );

            var items = pagedCompetitions.Select(c => new ArchivedCompetitionResponse
            {
                Id = c.Id,
                Title = c.Title,
                Description = c.Description,
                CoverImageUrl = c.CoverImageUrl,
                Category = c.Category,
                Level = c.Level,
                RegistrationCount = registrationCounts.TryGetValue(c.Id, out var rc) ? rc : 0,
                WorkCount = workCounts.TryGetValue(c.Id, out var wc) ? wc : 0,
                ResultPublishTime = c.ResultPublishTime,
                AwardedWorks = awardedWorksDict.TryGetValue(c.Id, out var awarded) 
                    ? awarded 
                    : new List<AwardedWorkSummary>()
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
                .Where(c => c.Id == competitionId)
                .Select(c => new 
                {
                    c.Id,
                    c.Title,
                    c.Description,
                    c.CoverImageUrl,
                    c.Category,
                    c.Level,
                    c.Status,
                    c.ResultPublishTime
                })
                .FirstOrDefaultAsync();

            if (competition == null)
            {
                return ApiResponse<ArchivedCompetitionResponse>.Fail("赛事不存在", 404);
            }

            if (competition.Status != (int)CompetitionStatus.Completed)
            {
                return ApiResponse<ArchivedCompetitionResponse>.Fail("该赛事尚未归档", 404);
            }

            var registrationCount = await _context.Registrations
                .CountAsync(r => r.CompetitionId == competitionId);

            var workCount = await _context.Works
                .CountAsync(w => w.CompetitionId == competitionId);

            var awardedWorks = await _context.AwardRecords
                .Include(ar => ar.AwardSetting)
                .Include(ar => ar.Work)
                    .ThenInclude(w => w.Registration)
                        .ThenInclude(r => r.User)
                .Where(ar => ar.Work.CompetitionId == competitionId)
                .Select(ar => new AwardedWorkSummary
                {
                    WorkId = ar.WorkId,
                    Title = ar.Work.Title,
                    AuthorName = ar.Work.Registration.TeamName ?? ar.Work.Registration.User.RealName,
                    AwardName = ar.AwardSetting.AwardName,
                    AwardLevel = ar.AwardSetting.AwardLevel,
                    FinalScore = ar.FinalScore
                })
                .OrderBy(aw => aw.AwardLevel)
                .ToListAsync();

            var response = new ArchivedCompetitionResponse
            {
                Id = competition.Id,
                Title = competition.Title,
                Description = competition.Description,
                CoverImageUrl = competition.CoverImageUrl,
                Category = competition.Category,
                Level = competition.Level,
                RegistrationCount = registrationCount,
                WorkCount = workCount,
                ResultPublishTime = competition.ResultPublishTime,
                AwardedWorks = awardedWorks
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

            var registration = await _context.Registrations
                .Include(r => r.User)
                .Include(r => r.TeamMembers)
                    .ThenInclude(tm => tm.User)
                .FirstOrDefaultAsync(r => r.Id == work.RegistrationId);

            var workFiles = await _context.WorkFiles
                .Where(f => f.WorkId == workId)
                .ToListAsync();

            var finalScore = await _context.WorkFinalScores
                .FirstOrDefaultAsync(fs => fs.WorkId == workId);

            var awardRecord = await _context.AwardRecords
                .Include(ar => ar.AwardSetting)
                .FirstOrDefaultAsync(ar => ar.WorkId == workId);

            var authorInfo = new AuthorInfoResponse
            {
                IsTeam = !string.IsNullOrEmpty(registration?.TeamName),
                TeamName = registration?.TeamName,
                Leader = registration?.TeamMembers
                    ?.FirstOrDefault(tm => tm.IsLeader)
                    ?.User?.ToUserInfoResponse() 
                    ?? registration?.User?.ToUserInfoResponse(),
                Members = registration?.TeamMembers?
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
                ScoreResult = finalScore != null ? new WorkScoreResult
                {
                    AverageScore = finalScore.AverageScore,
                    TrimmedAverageScore = finalScore.TrimmedAverageScore,
                    Rank = finalScore.Rank,
                    JudgeCount = finalScore.JudgeCount,
                    MaxScore = finalScore.MaxScore,
                    MinScore = finalScore.MinScore
                } : null,
                AwardResult = awardRecord != null ? new WorkAwardResult
                {
                    AwardName = awardRecord.AwardSetting?.AwardName ?? string.Empty,
                    AwardLevel = awardRecord.AwardSetting?.AwardLevel ?? 999,
                    FinalRank = awardRecord.FinalRank,
                    FinalScore = awardRecord.FinalScore,
                    CertificateNumber = awardRecord.CertificateNumber,
                    IsPublished = awardRecord.IsPublished
                } : null,
                Files = workFiles.Select(f => f.ToWorkFileResponse()).ToList(),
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
                .Where(c => c.Status == (int)CompetitionStatus.Completed)
                .AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                queryable = queryable.Where(c => 
                    c.Title.Contains(keyword) ||
                    (c.Description != null && c.Description.Contains(keyword)) ||
                    (c.Category != null && c.Category.Contains(keyword)) ||
                    (c.Level != null && c.Level.Contains(keyword)));
            }

            var totalCount = await queryable.CountAsync();

            queryable = queryable
                .OrderByDescending(c => c.ResultPublishTime)
                .ThenByDescending(c => c.CreatedAt);

            var pagedCompetitions = await queryable
                .Skip((query.PageIndex - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(c => new 
                {
                    c.Id,
                    c.Title,
                    c.Description,
                    c.CoverImageUrl,
                    c.Category,
                    c.Level,
                    c.ResultPublishTime
                })
                .ToListAsync();

            var competitionIds = pagedCompetitions.Select(c => c.Id).ToList();

            var registrationCounts = await _context.Registrations
                .Where(r => competitionIds.Contains(r.CompetitionId))
                .GroupBy(r => r.CompetitionId)
                .Select(g => new { CompetitionId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.CompetitionId, x => x.Count);

            var workCounts = await _context.Works
                .Where(w => competitionIds.Contains(w.CompetitionId))
                .GroupBy(w => w.CompetitionId)
                .Select(g => new { CompetitionId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.CompetitionId, x => x.Count);

            var allAwardedWorks = await _context.AwardRecords
                .Include(ar => ar.AwardSetting)
                .Include(ar => ar.Work)
                    .ThenInclude(w => w.Registration)
                        .ThenInclude(r => r.User)
                .Where(ar => competitionIds.Contains(ar.Work.CompetitionId))
                .GroupBy(ar => ar.Work.CompetitionId)
                .ToDictionaryAsync(
                    g => g.Key,
                    g => g.Select(ar => new AwardedWorkSummary
                    {
                        WorkId = ar.WorkId,
                        Title = ar.Work.Title,
                        AuthorName = ar.Work.Registration.TeamName ?? ar.Work.Registration.User.RealName,
                        AwardName = ar.AwardSetting.AwardName,
                        AwardLevel = ar.AwardSetting.AwardLevel,
                        FinalScore = ar.FinalScore
                    })
                    .OrderBy(aw => aw.AwardLevel)
                    .ToList()
                );

            var items = pagedCompetitions.Select(c => new ArchivedCompetitionResponse
            {
                Id = c.Id,
                Title = c.Title,
                Description = c.Description,
                CoverImageUrl = c.CoverImageUrl,
                Category = c.Category,
                Level = c.Level,
                RegistrationCount = registrationCounts.TryGetValue(c.Id, out var rc) ? rc : 0,
                WorkCount = workCounts.TryGetValue(c.Id, out var wc) ? wc : 0,
                ResultPublishTime = c.ResultPublishTime,
                AwardedWorks = allAwardedWorks.TryGetValue(c.Id, out var awarded) 
                    ? awarded 
                    : new List<AwardedWorkSummary>()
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
            var totalCompetitions = await _context.Competitions.CountAsync();
            
            var completedCompetitions = await _context.Competitions
                .CountAsync(c => c.Status == (int)CompetitionStatus.Completed);

            var archivedWorks = await _context.Works
                .CountAsync(w => w.Status == (int)WorkStatus.Archived);

            var totalParticipants = await _context.Registrations
                .CountAsync(r => r.Status == (int)RegistrationStatus.Approved);

            var awardedWorks = await _context.AwardRecords
                .CountAsync(a => a.IsPublished);

            var totalWorks = await _context.Works.CountAsync();

            var statistics = new ArchiveStatistics
            {
                TotalCompetitions = totalCompetitions,
                ArchivedCompetitions = completedCompetitions,
                TotalParticipants = totalParticipants,
                TotalWorks = totalWorks,
                AwardedWorks = awardedWorks
            };

            return ApiResponse<ArchiveStatistics>.Ok(statistics);
        }

        /// <summary>
        /// 获取各年份赛事数量
        /// 优化：使用分组查询一次性获取所有统计数据，避免循环内查询
        /// </summary>
        public async Task<ApiResponse<List<YearlyStatistics>>> GetYearlyStatisticsAsync()
        {
            var competitionsByYear = await _context.Competitions
                .Where(c => c.Status == (int)CompetitionStatus.Completed && 
                    c.ResultPublishTime.HasValue)
                .GroupBy(c => c.ResultPublishTime!.Value.Year)
                .Select(g => new 
                {
                    Year = g.Key,
                    CompetitionIds = g.Select(c => c.Id).ToList()
                })
                .ToListAsync();

            var allCompetitionIds = competitionsByYear
                .SelectMany(x => x.CompetitionIds)
                .ToList();

            var participantCounts = await _context.Registrations
                .Where(r => allCompetitionIds.Contains(r.CompetitionId) && 
                    r.Status == (int)RegistrationStatus.Approved)
                .GroupBy(r => r.CompetitionId)
                .Select(g => new { CompetitionId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.CompetitionId, x => x.Count);

            var workCounts = await _context.Works
                .Where(w => allCompetitionIds.Contains(w.CompetitionId))
                .GroupBy(w => w.CompetitionId)
                .Select(g => new { CompetitionId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.CompetitionId, x => x.Count);

            var yearlyStats = competitionsByYear.Select(g => new YearlyStatistics
            {
                Year = g.Year,
                CompetitionCount = g.CompetitionIds.Count,
                ParticipantCount = g.CompetitionIds
                    .Sum(id => participantCounts.TryGetValue(id, out var c) ? c : 0),
                WorkCount = g.CompetitionIds
                    .Sum(id => workCounts.TryGetValue(id, out var c) ? c : 0)
            })
            .OrderByDescending(s => s.Year)
            .ToList();

            return ApiResponse<List<YearlyStatistics>>.Ok(yearlyStats);
        }

        #endregion
    }
}
