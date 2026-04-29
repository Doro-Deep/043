using Microsoft.EntityFrameworkCore;
using CampusCompetitionSystem.Core.DTOs;
using CampusCompetitionSystem.Core.Entities;
using CampusCompetitionSystem.Core.Extensions;
using CampusCompetitionSystem.Core.Interfaces;
using CampusCompetitionSystem.Infrastructure.Data;

namespace CampusCompetitionSystem.Infrastructure.Services
{
    /// <summary>
    /// 排名与获奖评定服务实现
    /// </summary>
    public class RankingService : IRankingService
    {
        private readonly AppDbContext _context;
        private readonly IAuthService _authService;

        public RankingService(AppDbContext context, IAuthService authService)
        {
            _context = context;
            _authService = authService;
        }

        #region 评分统计

        /// <summary>
        /// 计算作品的最终评分
        /// </summary>
        public async Task<ApiResponse<bool>> CalculateWorkFinalScoreAsync(int workId)
        {
            var work = await _context.Works
                .Include(w => w.Scores)
                .FirstOrDefaultAsync(w => w.Id == workId);

            if (work == null)
            {
                return ApiResponse<bool>.Fail("作品不存在", 404);
            }

            if (!work.Scores.Any())
            {
                return ApiResponse<bool>.Fail("作品暂无评分记录", 400);
            }

            var scores = work.Scores.Select(s => s.TotalScore).ToList();
            var judgeCount = scores.Count;

            var averageScore = scores.Average();
            var maxScore = scores.Max();
            var minScore = scores.Min();

            decimal trimmedAverageScore;
            if (judgeCount > 2)
            {
                var trimmedScores = scores.OrderBy(s => s).Skip(1).Take(judgeCount - 2);
                trimmedAverageScore = trimmedScores.Any() ? trimmedScores.Average() : averageScore;
            }
            else
            {
                trimmedAverageScore = averageScore;
            }

            var variance = scores.Sum(s => (s - averageScore) * (s - averageScore)) / judgeCount;
            var standardDeviation = (decimal)Math.Sqrt((double)variance);

            var finalScore = await _context.WorkFinalScores
                .FirstOrDefaultAsync(f => f.WorkId == workId);

            if (finalScore == null)
            {
                finalScore = new WorkFinalScore
                {
                    WorkId = workId,
                    AverageScore = Math.Round(averageScore, 2),
                    TrimmedAverageScore = Math.Round(trimmedAverageScore, 2),
                    WeightedAverageScore = Math.Round(averageScore, 2),
                    JudgeCount = judgeCount,
                    MaxScore = Math.Round(maxScore, 2),
                    MinScore = Math.Round(minScore, 2),
                    StandardDeviation = Math.Round(standardDeviation, 2),
                    Rank = 0,
                    CalculatedAt = DateTime.Now
                };

                _context.WorkFinalScores.Add(finalScore);
            }
            else
            {
                finalScore.AverageScore = Math.Round(averageScore, 2);
                finalScore.TrimmedAverageScore = Math.Round(trimmedAverageScore, 2);
                finalScore.WeightedAverageScore = Math.Round(averageScore, 2);
                finalScore.JudgeCount = judgeCount;
                finalScore.MaxScore = Math.Round(maxScore, 2);
                finalScore.MinScore = Math.Round(minScore, 2);
                finalScore.StandardDeviation = Math.Round(standardDeviation, 2);
                finalScore.CalculatedAt = DateTime.Now;
            }

            await _context.SaveChangesAsync();

            return ApiResponse<bool>.Ok(true, "评分计算完成");
        }

        /// <summary>
        /// 批量计算赛事所有作品的最终评分
        /// </summary>
        public async Task<ApiResponse<int>> CalculateAllFinalScoresAsync(int competitionId)
        {
            var works = await _context.Works
                .Include(w => w.Scores)
                .Where(w => w.CompetitionId == competitionId && w.Scores.Any())
                .ToListAsync();

            if (!works.Any())
            {
                return ApiResponse<int>.Ok(0, "没有需要计算评分的作品");
            }

            var calculatedCount = 0;
            foreach (var work in works)
            {
                var scores = work.Scores.Select(s => s.TotalScore).ToList();
                var judgeCount = scores.Count;

                if (judgeCount == 0) continue;

                var averageScore = scores.Average();
                var maxScore = scores.Max();
                var minScore = scores.Min();

                decimal trimmedAverageScore;
                if (judgeCount > 2)
                {
                    var trimmedScores = scores.OrderBy(s => s).Skip(1).Take(judgeCount - 2);
                    trimmedAverageScore = trimmedScores.Any() ? trimmedScores.Average() : averageScore;
                }
                else
                {
                    trimmedAverageScore = averageScore;
                }

                var variance = scores.Sum(s => (s - averageScore) * (s - averageScore)) / judgeCount;
                var standardDeviation = (decimal)Math.Sqrt((double)variance);

                var finalScore = await _context.WorkFinalScores
                    .FirstOrDefaultAsync(f => f.WorkId == work.Id);

                if (finalScore == null)
                {
                    finalScore = new WorkFinalScore
                    {
                        WorkId = work.Id,
                        AverageScore = Math.Round(averageScore, 2),
                        TrimmedAverageScore = Math.Round(trimmedAverageScore, 2),
                        WeightedAverageScore = Math.Round(averageScore, 2),
                        JudgeCount = judgeCount,
                        MaxScore = Math.Round(maxScore, 2),
                        MinScore = Math.Round(minScore, 2),
                        StandardDeviation = Math.Round(standardDeviation, 2),
                        Rank = 0,
                        CalculatedAt = DateTime.Now
                    };

                    _context.WorkFinalScores.Add(finalScore);
                }
                else
                {
                    finalScore.AverageScore = Math.Round(averageScore, 2);
                    finalScore.TrimmedAverageScore = Math.Round(trimmedAverageScore, 2);
                    finalScore.WeightedAverageScore = Math.Round(averageScore, 2);
                    finalScore.JudgeCount = judgeCount;
                    finalScore.MaxScore = Math.Round(maxScore, 2);
                    finalScore.MinScore = Math.Round(minScore, 2);
                    finalScore.StandardDeviation = Math.Round(standardDeviation, 2);
                    finalScore.CalculatedAt = DateTime.Now;
                }

                calculatedCount++;
            }

            await _context.SaveChangesAsync();

            return ApiResponse<int>.Ok(calculatedCount, $"已计算{calculatedCount}个作品的评分");
        }

        #endregion

        #region 排名计算

        /// <summary>
        /// 计算赛事排名
        /// </summary>
        public async Task<ApiResponse<List<RankingResponse>>> CalculateRankingAsync(
            int competitionId, bool useTrimmedAverage = true)
        {
            var competition = await _context.Competitions
                .Include(c => c.Works)
                    .ThenInclude(w => w.FinalScore)
                .FirstOrDefaultAsync(c => c.Id == competitionId);

            if (competition == null)
            {
                return ApiResponse<List<RankingResponse>>.Fail("赛事不存在", 404);
            }

            var worksWithScores = competition.Works
                .Where(w => w.FinalScore != null)
                .ToList();

            if (!worksWithScores.Any())
            {
                return ApiResponse<List<RankingResponse>>.Ok(new List<RankingResponse>(), "暂无排名数据");
            }

            var rankedWorks = useTrimmedAverage
                ? worksWithScores.OrderByDescending(w => w.FinalScore!.TrimmedAverageScore).ToList()
                : worksWithScores.OrderByDescending(w => w.FinalScore!.AverageScore).ToList();

            var rankings = new List<RankingResponse>();
            var currentRank = 1;
            var previousScore = -1m;

            for (var i = 0; i < rankedWorks.Count; i++)
            {
                var work = rankedWorks[i];
                var score = useTrimmedAverage 
                    ? work.FinalScore!.TrimmedAverageScore 
                    : work.FinalScore!.AverageScore;

                if (i > 0 && score != previousScore)
                {
                    currentRank = i + 1;
                }

                work.FinalScore.Rank = currentRank;

                var authorName = work.Registration?.TeamName ?? 
                                work.Registration?.User?.RealName ?? string.Empty;

                rankings.Add(new RankingResponse
                {
                    Rank = currentRank,
                    WorkId = work.Id,
                    WorkTitle = work.Title,
                    BlindReviewCode = work.BlindReviewCode,
                    AuthorName = authorName,
                    AverageScore = work.FinalScore.AverageScore,
                    TrimmedAverageScore = work.FinalScore.TrimmedAverageScore,
                    JudgeCount = work.FinalScore.JudgeCount,
                    StandardDeviation = work.FinalScore.StandardDeviation,
                    AwardName = work.AwardRecord?.AwardSetting?.AwardName
                });

                previousScore = score;
            }

            await _context.SaveChangesAsync();

            return ApiResponse<List<RankingResponse>>.Ok(rankings, "排名计算完成");
        }

        /// <summary>
        /// 获取赛事排名（已计算好的）
        /// </summary>
        public async Task<ApiResponse<PagedResult<RankingResponse>>> GetRankingAsync(
            int competitionId, PagingQuery query)
        {
            var finalScores = await _context.WorkFinalScores
                .Include(f => f.Work)
                    .ThenInclude(w => w.Registration)
                        .ThenInclude(r => r!.User)
                .Include(f => f.Work)
                    .ThenInclude(w => w.AwardRecord)
                        .ThenInclude(a => a!.AwardSetting)
                .Where(f => f.Work!.CompetitionId == competitionId)
                .OrderBy(f => f.Rank)
                .ThenBy(f => f.WorkId)
                .ToListAsync();

            var rankings = finalScores.Select(f => new RankingResponse
            {
                Rank = f.Rank,
                WorkId = f.WorkId,
                WorkTitle = f.Work!.Title,
                BlindReviewCode = f.Work.BlindReviewCode,
                AuthorName = f.Work.Registration?.TeamName ?? 
                            f.Work.Registration?.User?.RealName ?? string.Empty,
                AverageScore = f.AverageScore,
                TrimmedAverageScore = f.TrimmedAverageScore,
                JudgeCount = f.JudgeCount,
                StandardDeviation = f.StandardDeviation,
                AwardName = f.Work.AwardRecord?.AwardSetting?.AwardName
            }).ToList();

            var totalCount = rankings.Count;
            var pagedItems = rankings
                .Skip((query.PageIndex - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToList();

            var result = new PagedResult<RankingResponse>
            {
                Items = pagedItems,
                TotalCount = totalCount,
                PageIndex = query.PageIndex,
                PageSize = query.PageSize
            };

            return ApiResponse<PagedResult<RankingResponse>>.Ok(result);
        }

        #endregion

        #region 奖项设置

        /// <summary>
        /// 创建奖项设置
        /// </summary>
        public async Task<ApiResponse<AwardSettingResponse>> CreateAwardSettingAsync(
            CreateAwardSettingRequest request, int userId)
        {
            if (!await _authService.VerifyCompetitionOrganizerAsync(userId, request.CompetitionId))
            {
                return ApiResponse<AwardSettingResponse>.Fail("没有权限添加奖项设置", 403);
            }

            var competition = await _context.Competitions.FindAsync(request.CompetitionId);
            if (competition == null)
            {
                return ApiResponse<AwardSettingResponse>.Fail("赛事不存在", 404);
            }

            var existingSetting = await _context.AwardSettings
                .FirstOrDefaultAsync(s => 
                    s.CompetitionId == request.CompetitionId && 
                    s.AwardLevel == request.AwardLevel);

            if (existingSetting != null)
            {
                return ApiResponse<AwardSettingResponse>.Fail(
                    "该等级的奖项已存在，请使用不同的等级值", 400);
            }

            var setting = new AwardSetting
            {
                CompetitionId = request.CompetitionId,
                AwardName = request.AwardName,
                AwardLevel = request.AwardLevel,
                Quota = request.Quota,
                MinimumScore = request.MinimumScore,
                SortOrder = request.SortOrder,
                IsEnabled = true,
                CreatedAt = DateTime.Now
            };

            _context.AwardSettings.Add(setting);
            await _context.SaveChangesAsync();

            var response = setting.ToAwardSettingResponse();
            return ApiResponse<AwardSettingResponse>.Ok(response, "奖项设置创建成功");
        }

        /// <summary>
        /// 更新奖项设置
        /// </summary>
        public async Task<ApiResponse<AwardSettingResponse>> UpdateAwardSettingAsync(
            int settingId, CreateAwardSettingRequest request, int userId)
        {
            var setting = await _context.AwardSettings.FindAsync(settingId);
            if (setting == null)
            {
                return ApiResponse<AwardSettingResponse>.Fail("奖项设置不存在", 404);
            }

            if (!await _authService.VerifyCompetitionOrganizerAsync(userId, setting.CompetitionId))
            {
                return ApiResponse<AwardSettingResponse>.Fail("没有权限修改奖项设置", 403);
            }

            setting.AwardName = request.AwardName;
            setting.AwardLevel = request.AwardLevel;
            setting.Quota = request.Quota;
            setting.MinimumScore = request.MinimumScore;
            setting.SortOrder = request.SortOrder;

            await _context.SaveChangesAsync();

            var response = setting.ToAwardSettingResponse();
            return ApiResponse<AwardSettingResponse>.Ok(response, "奖项设置更新成功");
        }

        /// <summary>
        /// 删除奖项设置
        /// </summary>
        public async Task<ApiResponse<bool>> DeleteAwardSettingAsync(int settingId, int userId)
        {
            var setting = await _context.AwardSettings
                .Include(s => s.AwardRecords)
                .FirstOrDefaultAsync(s => s.Id == settingId);

            if (setting == null)
            {
                return ApiResponse<bool>.Fail("奖项设置不存在", 404);
            }

            if (!await _authService.VerifyCompetitionOrganizerAsync(userId, setting.CompetitionId))
            {
                return ApiResponse<bool>.Fail("没有权限删除奖项设置", 403);
            }

            if (setting.AwardRecords.Any())
            {
                return ApiResponse<bool>.Fail("该奖项已有获奖记录，无法删除", 400);
            }

            _context.AwardSettings.Remove(setting);
            await _context.SaveChangesAsync();

            return ApiResponse<bool>.Ok(true, "奖项设置删除成功");
        }

        /// <summary>
        /// 获取赛事的奖项设置列表
        /// </summary>
        public async Task<ApiResponse<List<AwardSettingResponse>>> GetAwardSettingsAsync(int competitionId)
        {
            var settings = await _context.AwardSettings
                .Include(s => s.AwardRecords)
                .Where(s => s.CompetitionId == competitionId && s.IsEnabled)
                .OrderBy(s => s.SortOrder)
                .ThenBy(s => s.AwardLevel)
                .ToListAsync();

            var responses = settings.Select(s => s.ToAwardSettingResponse()).ToList();
            return ApiResponse<List<AwardSettingResponse>>.Ok(responses);
        }

        #endregion

        #region 获奖评定

        /// <summary>
        /// 自动评定获奖
        /// </summary>
        public async Task<ApiResponse<int>> AutoAwardAsync(int competitionId, int userId)
        {
            if (!await _authService.VerifyCompetitionOrganizerAsync(userId, competitionId))
            {
                return ApiResponse<int>.Fail("没有权限进行获奖评定", 403);
            }

            var existingAwards = await _context.AwardRecords
                .Where(a => a.CompetitionId == competitionId)
                .ToListAsync();

            if (existingAwards.Any())
            {
                return ApiResponse<int>.Fail("该赛事已进行过获奖评定", 400);
            }

            var awardSettings = await _context.AwardSettings
                .Where(s => s.CompetitionId == competitionId && s.IsEnabled)
                .OrderBy(s => s.SortOrder)
                .ThenBy(s => s.AwardLevel)
                .ToListAsync();

            if (!awardSettings.Any())
            {
                return ApiResponse<int>.Fail("请先配置奖项设置", 400);
            }

            var rankingResult = await CalculateRankingAsync(competitionId, true);
            if (!rankingResult.Success || !rankingResult.Data.Any())
            {
                return ApiResponse<int>.Fail("没有排名数据，无法进行获奖评定", 400);
            }

            var rankings = rankingResult.Data;
            var awardedCount = 0;

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                foreach (var setting in awardSettings)
                {
                    var qualifyingWorks = rankings
                        .Where(r => r.TrimmedAverageScore >= setting.MinimumScore)
                        .ToList();

                    var toAward = setting.Quota > 0
                        ? qualifyingWorks.Take(setting.Quota)
                        : qualifyingWorks;

                    foreach (var ranking in toAward)
                    {
                        var finalScore = await _context.WorkFinalScores
                            .FirstOrDefaultAsync(f => f.WorkId == ranking.WorkId);

                        if (finalScore == null) continue;

                        var awardRecord = new AwardRecord
                        {
                            CompetitionId = competitionId,
                            WorkId = ranking.WorkId,
                            AwardSettingId = setting.Id,
                            FinalRank = ranking.Rank,
                            FinalScore = ranking.TrimmedAverageScore,
                            IsPublished = false,
                            CreatedAt = DateTime.Now
                        };

                        _context.AwardRecords.Add(awardRecord);
                        awardedCount++;
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return ApiResponse<int>.Ok(awardedCount, $"成功评定{awardedCount}个获奖作品");
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        /// <summary>
        /// 手动调整获奖
        /// </summary>
        public async Task<ApiResponse<bool>> ManualAwardAsync(
            int workId, int awardSettingId, int userId)
        {
            var work = await _context.Works
                .Include(w => w.AwardRecord)
                .FirstOrDefaultAsync(w => w.Id == workId);

            if (work == null)
            {
                return ApiResponse<bool>.Fail("作品不存在", 404);
            }

            var setting = await _context.AwardSettings
                .FirstOrDefaultAsync(s => s.Id == awardSettingId);

            if (setting == null)
            {
                return ApiResponse<bool>.Fail("奖项设置不存在", 404);
            }

            if (!await _authService.VerifyCompetitionOrganizerAsync(userId, work.CompetitionId))
            {
                return ApiResponse<bool>.Fail("没有权限调整获奖", 403);
            }

            if (work.AwardRecord != null)
            {
                work.AwardRecord.AwardSettingId = awardSettingId;
            }
            else
            {
                var finalScore = await _context.WorkFinalScores
                    .FirstOrDefaultAsync(f => f.WorkId == workId);

                var awardRecord = new AwardRecord
                {
                    CompetitionId = work.CompetitionId,
                    WorkId = workId,
                    AwardSettingId = awardSettingId,
                    FinalRank = finalScore?.Rank ?? 0,
                    FinalScore = finalScore?.TrimmedAverageScore ?? 0,
                    IsPublished = false,
                    CreatedAt = DateTime.Now
                };

                _context.AwardRecords.Add(awardRecord);
            }

            await _context.SaveChangesAsync();

            return ApiResponse<bool>.Ok(true, "获奖调整成功");
        }

        /// <summary>
        /// 取消获奖
        /// </summary>
        public async Task<ApiResponse<bool>> CancelAwardAsync(int awardRecordId, int userId)
        {
            var awardRecord = await _context.AwardRecords
                .FirstOrDefaultAsync(a => a.Id == awardRecordId);

            if (awardRecord == null)
            {
                return ApiResponse<bool>.Fail("获奖记录不存在", 404);
            }

            if (!await _authService.VerifyCompetitionOrganizerAsync(userId, awardRecord.CompetitionId))
            {
                return ApiResponse<bool>.Fail("没有权限取消获奖", 403);
            }

            if (awardRecord.IsPublished)
            {
                return ApiResponse<bool>.Fail("已公示的获奖记录无法取消", 400);
            }

            _context.AwardRecords.Remove(awardRecord);
            await _context.SaveChangesAsync();

            return ApiResponse<bool>.Ok(true, "获奖已取消");
        }

        /// <summary>
        /// 公示获奖结果
        /// </summary>
        public async Task<ApiResponse<bool>> PublishAwardResultAsync(int competitionId, int userId)
        {
            if (!await _authService.VerifyCompetitionOrganizerAsync(userId, competitionId))
            {
                return ApiResponse<bool>.Fail("没有权限公示获奖结果", 403);
            }

            var awardRecords = await _context.AwardRecords
                .Where(a => a.CompetitionId == competitionId && !a.IsPublished)
                .ToListAsync();

            if (!awardRecords.Any())
            {
                return ApiResponse<bool>.Ok(true, "没有需要公示的获奖记录");
            }

            var now = DateTime.Now;
            foreach (var record in awardRecords)
            {
                record.IsPublished = true;
                record.PublishedAt = now;

                if (string.IsNullOrEmpty(record.CertificateNumber))
                {
                    record.CertificateNumber = GenerateCertificateNumber(record.CompetitionId, record.Id);
                }
            }

            var competition = await _context.Competitions.FindAsync(competitionId);
            if (competition != null)
            {
                competition.ResultPublishTime = now;
            }

            await _context.SaveChangesAsync();

            return ApiResponse<bool>.Ok(true, "获奖结果已公示");
        }

        #endregion

        #region 获奖查询

        /// <summary>
        /// 获取赛事获奖列表
        /// </summary>
        public async Task<ApiResponse<List<AwardRecordResponse>>> GetAwardRecordsAsync(
            int competitionId, bool onlyPublished = false)
        {
            var query = _context.AwardRecords
                .Include(a => a.Competition)
                .Include(a => a.Work)
                    .ThenInclude(w => w!.Registration)
                        .ThenInclude(r => r!.User)
                .Include(a => a.AwardSetting)
                .Where(a => a.CompetitionId == competitionId)
                .AsQueryable();

            if (onlyPublished)
            {
                query = query.Where(a => a.IsPublished);
            }

            var records = await query
                .OrderBy(a => a.AwardSetting!.SortOrder)
                .ThenBy(a => a.FinalRank)
                .ToListAsync();

            var responses = records.Select(r => r.ToAwardRecordResponse()).ToList();
            return ApiResponse<List<AwardRecordResponse>>.Ok(responses);
        }

        /// <summary>
        /// 获取我的获奖记录
        /// </summary>
        public async Task<ApiResponse<PagedResult<AwardRecordResponse>>> GetMyAwardsAsync(
            int userId, PagingQuery query)
        {
            var queryable = _context.AwardRecords
                .Include(a => a.Competition)
                .Include(a => a.Work)
                    .ThenInclude(w => w!.Registration)
                        .ThenInclude(r => r!.User)
                .Include(a => a.Work)
                    .ThenInclude(w => w!.Registration)
                        .ThenInclude(r => r!.TeamMembers)
                .Include(a => a.AwardSetting)
                .Where(a => a.IsPublished &&
                    (a.Work!.Registration!.UserId == userId ||
                     a.Work.Registration.TeamMembers.Any(tm => tm.UserId == userId)))
                .AsQueryable();

            var totalCount = await queryable.CountAsync();

            queryable = queryable
                .OrderByDescending(a => a.PublishedAt)
                .ThenBy(a => a.AwardSetting!.SortOrder);

            var items = await queryable
                .Skip((query.PageIndex - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(r => r.ToAwardRecordResponse())
                .ToListAsync();

            var result = new PagedResult<AwardRecordResponse>
            {
                Items = items,
                TotalCount = totalCount,
                PageIndex = query.PageIndex,
                PageSize = query.PageSize
            };

            return ApiResponse<PagedResult<AwardRecordResponse>>.Ok(result);
        }

        /// <summary>
        /// 生成证书编号
        /// </summary>
        public async Task<ApiResponse<string>> GenerateCertificateNumberAsync(int awardRecordId)
        {
            var awardRecord = await _context.AwardRecords
                .Include(a => a.Competition)
                .FirstOrDefaultAsync(a => a.Id == awardRecordId);

            if (awardRecord == null)
            {
                return ApiResponse<string>.Fail("获奖记录不存在", 404);
            }

            var certificateNumber = GenerateCertificateNumber(
                awardRecord.CompetitionId, awardRecord.Id);

            awardRecord.CertificateNumber = certificateNumber;
            await _context.SaveChangesAsync();

            return ApiResponse<string>.Ok(certificateNumber, "证书编号生成成功");
        }

        #endregion

        #region 私有方法

        /// <summary>
        /// 生成证书编号
        /// 格式：年份 + 赛事类型 + 赛事ID + 获奖等级 + 序号
        /// 示例：2024CS001G01
        /// </summary>
        private static string GenerateCertificateNumber(int competitionId, int awardRecordId)
        {
            var year = DateTime.Now.Year.ToString();
            var competitionType = "CS";
            var compId = competitionId.ToString("D3");
            var level = "G";
            var serial = awardRecordId.ToString("D3");

            return $"{year}{competitionType}{compId}{level}{serial}";
        }

        #endregion
    }
}
