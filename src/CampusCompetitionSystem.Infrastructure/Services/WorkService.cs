using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using CampusCompetitionSystem.Core.DTOs;
using CampusCompetitionSystem.Core.Entities;
using CampusCompetitionSystem.Core.Extensions;
using CampusCompetitionSystem.Core.Interfaces;
using CampusCompetitionSystem.Infrastructure.Data;

namespace CampusCompetitionSystem.Infrastructure.Services
{
    /// <summary>
    /// 作品服务实现
    /// </summary>
    public class WorkService : IWorkService
    {
        private readonly AppDbContext _context;
        private readonly IAuthService _authService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<WorkService> _logger;

        public WorkService(
            AppDbContext context,
            IAuthService authService,
            IConfiguration configuration,
            ILogger<WorkService> logger)
        {
            _context = context;
            _authService = authService;
            _configuration = configuration;
            _logger = logger;
        }

        #region 作品管理

        /// <summary>
        /// 创建/保存作品草稿
        /// </summary>
        public async Task<ApiResponse<WorkDetailResponse>> SaveDraftAsync(SaveWorkRequest request, int userId)
        {
            var registration = await _context.Registrations
                .Include(r => r.Competition)
                .FirstOrDefaultAsync(r => r.Id == request.RegistrationId);

            if (registration == null)
            {
                return ApiResponse<WorkDetailResponse>.Fail("报名记录不存在", 404);
            }

            if (registration.Status != (int)RegistrationStatus.Approved)
            {
                return ApiResponse<WorkDetailResponse>.Fail("报名审核未通过，无法提交作品", 400);
            }

            var isAuthor = registration.UserId == userId ||
                registration.TeamMembers.Any(tm => tm.UserId == userId);

            if (!isAuthor)
            {
                return ApiResponse<WorkDetailResponse>.Fail("没有权限创建该作品", 403);
            }

            if (registration.Competition == null)
            {
                return ApiResponse<WorkDetailResponse>.Fail("赛事信息不存在", 404);
            }

            var now = DateTime.Now;
            if (now < registration.Competition.SubmissionStartTime)
            {
                return ApiResponse<WorkDetailResponse>.Fail("作品提交时间尚未开始", 400);
            }

            var existingWorks = await _context.Works
                .CountAsync(w => w.RegistrationId == request.RegistrationId);

            if (existingWorks >= registration.Competition.MaxWorksPerUser)
            {
                return ApiResponse<WorkDetailResponse>.Fail(
                    $"最多只能提交{registration.Competition.MaxWorksPerUser}个作品", 400);
            }

            var work = new Work
            {
                CompetitionId = registration.CompetitionId,
                RegistrationId = request.RegistrationId,
                Title = request.Title,
                Description = request.Description,
                DetailContent = request.DetailContent,
                Status = (int)WorkStatus.Draft,
                CreatedAt = now,
                UpdatedAt = now
            };

            _context.Works.Add(work);
            await _context.SaveChangesAsync();

            var response = await GetWorkDetailResponseAsync(work.Id);
            return ApiResponse<WorkDetailResponse>.Ok(response, "作品草稿保存成功");
        }

        /// <summary>
        /// 更新作品
        /// </summary>
        public async Task<ApiResponse<WorkDetailResponse>> UpdateAsync(
            int workId, SaveWorkRequest request, int userId)
        {
            var work = await _context.Works
                .Include(w => w.Registration)
                .FirstOrDefaultAsync(w => w.Id == workId);

            if (work == null)
            {
                return ApiResponse<WorkDetailResponse>.Fail("作品不存在", 404);
            }

            if (work.Status != (int)WorkStatus.Draft)
            {
                return ApiResponse<WorkDetailResponse>.Fail("只能修改草稿状态的作品", 400);
            }

            if (work.Registration == null)
            {
                return ApiResponse<WorkDetailResponse>.Fail("报名信息不存在", 404);
            }

            var isAuthor = work.Registration.UserId == userId ||
                work.Registration.TeamMembers.Any(tm => tm.UserId == userId);

            if (!isAuthor)
            {
                return ApiResponse<WorkDetailResponse>.Fail("没有权限修改该作品", 403);
            }

            work.Title = request.Title;
            work.Description = request.Description;
            work.DetailContent = request.DetailContent;
            work.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            var response = await GetWorkDetailResponseAsync(work.Id);
            return ApiResponse<WorkDetailResponse>.Ok(response, "作品更新成功");
        }

        /// <summary>
        /// 提交作品
        /// </summary>
        public async Task<ApiResponse<bool>> SubmitAsync(int workId, int userId)
        {
            var work = await _context.Works
                .Include(w => w.Registration)
                    .ThenInclude(r => r!.Competition)
                .Include(w => w.WorkFiles)
                .FirstOrDefaultAsync(w => w.Id == workId);

            if (work == null)
            {
                return ApiResponse<bool>.Fail("作品不存在", 404);
            }

            if (work.Status != (int)WorkStatus.Draft)
            {
                return ApiResponse<bool>.Fail("该作品已提交", 400);
            }

            if (work.Registration == null)
            {
                return ApiResponse<bool>.Fail("报名信息不存在", 404);
            }

            var isAuthor = work.Registration.UserId == userId ||
                work.Registration.TeamMembers.Any(tm => tm.UserId == userId);

            if (!isAuthor)
            {
                return ApiResponse<bool>.Fail("没有权限提交该作品", 403);
            }

            var competition = work.Registration.Competition;
            if (competition == null)
            {
                return ApiResponse<bool>.Fail("赛事信息不存在", 404);
            }

            var now = DateTime.Now;
            if (now > competition.SubmissionEndTime)
            {
                return ApiResponse<bool>.Fail("作品提交时间已截止", 400);
            }

            if (!work.WorkFiles.Any())
            {
                return ApiResponse<bool>.Fail("请至少上传一个作品文件", 400);
            }

            work.Status = (int)WorkStatus.Submitted;
            work.SubmittedAt = now;
            work.UpdatedAt = now;

            await _context.SaveChangesAsync();

            _logger.LogInformation("用户 {UserId} 提交作品 {WorkId}", userId, workId);

            return ApiResponse<bool>.Ok(true, "作品提交成功");
        }

        /// <summary>
        /// 撤回作品
        /// </summary>
        public async Task<ApiResponse<bool>> WithdrawAsync(int workId, int userId)
        {
            var work = await _context.Works
                .Include(w => w.Registration)
                    .ThenInclude(r => r!.Competition)
                .FirstOrDefaultAsync(w => w.Id == workId);

            if (work == null)
            {
                return ApiResponse<bool>.Fail("作品不存在", 404);
            }

            if (work.Status != (int)WorkStatus.Submitted)
            {
                return ApiResponse<bool>.Fail("只能撤回已提交状态的作品", 400);
            }

            if (work.Registration == null)
            {
                return ApiResponse<bool>.Fail("报名信息不存在", 404);
            }

            var isAuthor = work.Registration.UserId == userId ||
                work.Registration.TeamMembers.Any(tm => tm.UserId == userId);

            if (!isAuthor)
            {
                return ApiResponse<bool>.Fail("没有权限撤回该作品", 403);
            }

            var competition = work.Registration.Competition;
            if (competition == null)
            {
                return ApiResponse<bool>.Fail("赛事信息不存在", 404);
            }

            var now = DateTime.Now;
            if (now > competition.SubmissionEndTime)
            {
                return ApiResponse<bool>.Fail("作品提交时间已截止，无法撤回", 400);
            }

            work.Status = (int)WorkStatus.Draft;
            work.UpdatedAt = now;

            await _context.SaveChangesAsync();

            return ApiResponse<bool>.Ok(true, "作品已撤回");
        }

        /// <summary>
        /// 删除作品
        /// </summary>
        public async Task<ApiResponse<bool>> DeleteAsync(int workId, int userId)
        {
            var work = await _context.Works
                .Include(w => w.Registration)
                .Include(w => w.WorkFiles)
                .FirstOrDefaultAsync(w => w.Id == workId);

            if (work == null)
            {
                return ApiResponse<bool>.Fail("作品不存在", 404);
            }

            if (work.Status == (int)WorkStatus.Reviewing ||
                work.Status == (int)WorkStatus.Reviewed ||
                work.Status == (int)WorkStatus.Archived)
            {
                return ApiResponse<bool>.Fail("该作品已进入评审流程，无法删除", 400);
            }

            if (work.Registration == null)
            {
                return ApiResponse<bool>.Fail("报名信息不存在", 404);
            }

            var isAuthor = work.Registration.UserId == userId ||
                work.Registration.TeamMembers.Any(tm => tm.UserId == userId);

            if (!isAuthor)
            {
                return ApiResponse<bool>.Fail("没有权限删除该作品", 403);
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                if (work.WorkFiles.Any())
                {
                    var storagePath = _configuration["AppSettings:FileStoragePath"] ?? "uploads";
                    foreach (var file in work.WorkFiles)
                    {
                        var filePath = Path.Combine(Directory.GetCurrentDirectory(), storagePath, file.FilePath);
                        if (File.Exists(filePath))
                        {
                            File.Delete(filePath);
                        }
                    }
                }

                _context.Works.Remove(work);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return ApiResponse<bool>.Ok(true, "作品删除成功");
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        #endregion

        #region 文件管理

        /// <summary>
        /// 上传作品文件
        /// </summary>
        public async Task<ApiResponse<WorkFileResponse>> UploadFileAsync(
            int workId, IFormFile file, int userId, string? description = null)
        {
            var work = await _context.Works
                .Include(w => w.Registration)
                .FirstOrDefaultAsync(w => w.Id == workId);

            if (work == null)
            {
                return ApiResponse<WorkFileResponse>.Fail("作品不存在", 404);
            }

            if (work.Status != (int)WorkStatus.Draft)
            {
                return ApiResponse<WorkFileResponse>.Fail("只能在草稿状态上传文件", 400);
            }

            if (work.Registration == null)
            {
                return ApiResponse<WorkFileResponse>.Fail("报名信息不存在", 404);
            }

            var isAuthor = work.Registration.UserId == userId ||
                work.Registration.TeamMembers.Any(tm => tm.UserId == userId);

            if (!isAuthor)
            {
                return ApiResponse<WorkFileResponse>.Fail("没有权限上传文件", 403);
            }

            var maxFileSizeMB = int.Parse(_configuration["AppSettings:MaxFileSizeInMB"] ?? "50");
            var allowedExtensions = (_configuration["AppSettings:AllowedFileExtensions"] ?? "")
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(e => e.Trim().ToLower())
                .ToList();

            if (file.Length > maxFileSizeMB * 1024 * 1024)
            {
                return ApiResponse<WorkFileResponse>.Fail(
                    $"文件大小不能超过{maxFileSizeMB}MB", 400);
            }

            var fileExtension = Path.GetExtension(file.FileName).ToLower();
            if (allowedExtensions.Any() && !allowedExtensions.Contains(fileExtension))
            {
                return ApiResponse<WorkFileResponse>.Fail(
                    $"不支持的文件类型，支持的类型：{string.Join(", ", allowedExtensions)}", 400);
            }

            var storagePath = _configuration["AppSettings:FileStoragePath"] ?? "uploads";
            var workDirectory = Path.Combine(storagePath, $"work_{workId}");
            var absoluteDirectory = Path.Combine(Directory.GetCurrentDirectory(), workDirectory);

            if (!Directory.Exists(absoluteDirectory))
            {
                Directory.CreateDirectory(absoluteDirectory);
            }

            var timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            var safeFileName = Path.GetFileNameWithoutExtension(file.FileName)
                .Replace(" ", "_")
                .Replace("/", "_")
                .Replace("\\", "_");

            var newFileName = $"{safeFileName}_{timestamp}{fileExtension}";
            var relativePath = Path.Combine(workDirectory, newFileName).Replace("\\", "/");
            var absolutePath = Path.Combine(absoluteDirectory, newFileName);

            using (var stream = new FileStream(absolutePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var workFile = new WorkFile
            {
                WorkId = workId,
                FileName = file.FileName,
                FilePath = relativePath,
                FileSize = file.Length,
                ContentType = file.ContentType,
                Description = description,
                CreatedAt = DateTime.Now
            };

            _context.WorkFiles.Add(workFile);
            work.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();

            var response = workFile.ToWorkFileResponse();
            return ApiResponse<WorkFileResponse>.Ok(response, "文件上传成功");
        }

        /// <summary>
        /// 删除作品文件
        /// </summary>
        public async Task<ApiResponse<bool>> DeleteFileAsync(int fileId, int userId)
        {
            var workFile = await _context.WorkFiles
                .Include(f => f.Work)
                    .ThenInclude(w => w!.Registration)
                .FirstOrDefaultAsync(f => f.Id == fileId);

            if (workFile == null)
            {
                return ApiResponse<bool>.Fail("文件不存在", 404);
            }

            if (workFile.Work == null || workFile.Work.Registration == null)
            {
                return ApiResponse<bool>.Fail("作品信息不存在", 404);
            }

            if (workFile.Work.Status != (int)WorkStatus.Draft)
            {
                return ApiResponse<bool>.Fail("只能删除草稿状态的作品文件", 400);
            }

            var isAuthor = workFile.Work.Registration.UserId == userId ||
                workFile.Work.Registration.TeamMembers.Any(tm => tm.UserId == userId);

            if (!isAuthor)
            {
                return ApiResponse<bool>.Fail("没有权限删除该文件", 403);
            }

            var storagePath = _configuration["AppSettings:FileStoragePath"] ?? "uploads";
            var absolutePath = Path.Combine(Directory.GetCurrentDirectory(), workFile.FilePath);

            if (File.Exists(absolutePath))
            {
                File.Delete(absolutePath);
            }

            _context.WorkFiles.Remove(workFile);
            workFile.Work.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();

            return ApiResponse<bool>.Ok(true, "文件删除成功");
        }

        #endregion

        #region 查询操作

        /// <summary>
        /// 获取赛事的作品列表
        /// </summary>
        public async Task<ApiResponse<PagedResult<WorkListResponse>>> GetByCompetitionAsync(
            int competitionId, PagingQuery query, int? status = null, int? userId = null)
        {
            if (userId.HasValue)
            {
                var isOrganizer = await _authService.VerifyCompetitionOrganizerAsync(userId.Value, competitionId);
                var isAdmin = await _authService.VerifyRoleAsync(userId.Value, SystemRoles.Admin);

                if (!isOrganizer && !isAdmin)
                {
                    return ApiResponse<PagedResult<WorkListResponse>>.Fail("没有权限查看", 403);
                }
            }

            var queryable = _context.Works
                .Include(w => w.Competition)
                .Include(w => w.Registration)
                    .ThenInclude(r => r!.User)
                .Include(w => w.WorkFiles)
                .Where(w => w.CompetitionId == competitionId)
                .AsQueryable();

            if (status.HasValue)
            {
                queryable = queryable.Where(w => w.Status == status.Value);
            }

            if (!string.IsNullOrEmpty(query.Keyword))
            {
                queryable = queryable.Where(w => 
                    w.Title.Contains(query.Keyword) ||
                    w.Description!.Contains(query.Keyword));
            }

            var totalCount = await queryable.CountAsync();

            queryable = queryable.OrderByDescending(w => w.CreatedAt);

            var items = await queryable
                .Skip((query.PageIndex - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(w => w.ToWorkListResponse())
                .ToListAsync();

            var result = new PagedResult<WorkListResponse>
            {
                Items = items,
                TotalCount = totalCount,
                PageIndex = query.PageIndex,
                PageSize = query.PageSize
            };

            return ApiResponse<PagedResult<WorkListResponse>>.Ok(result);
        }

        /// <summary>
        /// 获取我的作品列表
        /// </summary>
        public async Task<ApiResponse<PagedResult<WorkListResponse>>> GetMyWorksAsync(
            int userId, PagingQuery query, int? competitionId = null)
        {
            var queryable = _context.Works
                .Include(w => w.Competition)
                .Include(w => w.Registration)
                    .ThenInclude(r => r!.User)
                .Include(w => w.WorkFiles)
                .Where(w => w.Registration != null &&
                    (w.Registration.UserId == userId ||
                     w.Registration.TeamMembers.Any(tm => tm.UserId == userId)))
                .AsQueryable();

            if (competitionId.HasValue)
            {
                queryable = queryable.Where(w => w.CompetitionId == competitionId.Value);
            }

            if (!string.IsNullOrEmpty(query.Keyword))
            {
                queryable = queryable.Where(w => 
                    w.Title.Contains(query.Keyword) ||
                    w.Competition!.Title.Contains(query.Keyword));
            }

            var totalCount = await queryable.CountAsync();

            queryable = queryable.OrderByDescending(w => w.CreatedAt);

            var items = await queryable
                .Skip((query.PageIndex - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(w => w.ToWorkListResponse())
                .ToListAsync();

            var result = new PagedResult<WorkListResponse>
            {
                Items = items,
                TotalCount = totalCount,
                PageIndex = query.PageIndex,
                PageSize = query.PageSize
            };

            return ApiResponse<PagedResult<WorkListResponse>>.Ok(result);
        }

        /// <summary>
        /// 获取作品详情
        /// </summary>
        public async Task<ApiResponse<WorkDetailResponse>> GetByIdAsync(int workId, int userId)
        {
            var work = await _context.Works
                .Include(w => w.Competition)
                .Include(w => w.Registration)
                    .ThenInclude(r => r!.User)
                .Include(w => w.WorkFiles)
                .Include(w => w.FinalScore)
                .Include(w => w.AwardRecord)
                    .ThenInclude(a => a!.AwardSetting)
                .FirstOrDefaultAsync(w => w.Id == workId);

            if (work == null)
            {
                return ApiResponse<WorkDetailResponse>.Fail("作品不存在", 404);
            }

            if (work.Registration == null)
            {
                return ApiResponse<WorkDetailResponse>.Fail("报名信息不存在", 404);
            }

            var isAuthor = work.Registration.UserId == userId ||
                work.Registration.TeamMembers.Any(tm => tm.UserId == userId);

            var isOrganizer = await _authService.VerifyCompetitionOrganizerAsync(userId, work.CompetitionId);
            var isAdmin = await _authService.VerifyRoleAsync(userId, SystemRoles.Admin);

            if (!isAuthor && !isOrganizer && !isAdmin)
            {
                return ApiResponse<WorkDetailResponse>.Fail("没有权限查看", 403);
            }

            var response = await GetWorkDetailResponseAsync(workId);
            return ApiResponse<WorkDetailResponse>.Ok(response);
        }

        /// <summary>
        /// 获取盲审作品详情（隐藏作者信息）
        /// </summary>
        public async Task<ApiResponse<BlindWorkDetailResponse>> GetBlindDetailAsync(int workId, int judgeId)
        {
            var work = await _context.Works
                .Include(w => w.WorkFiles)
                .FirstOrDefaultAsync(w => w.Id == workId);

            if (work == null)
            {
                return ApiResponse<BlindWorkDetailResponse>.Fail("作品不存在", 404);
            }

            var isJudge = await _authService.VerifyCompetitionJudgeAsync(judgeId, work.CompetitionId);
            var isAdmin = await _authService.VerifyRoleAsync(judgeId, SystemRoles.Admin);

            if (!isJudge && !isAdmin)
            {
                return ApiResponse<BlindWorkDetailResponse>.Fail("没有权限查看", 403);
            }

            var response = new BlindWorkDetailResponse
            {
                Id = work.Id,
                BlindReviewCode = work.BlindReviewCode ?? $"W{work.Id:D4}",
                Title = work.Title,
                Description = work.Description,
                DetailContent = work.DetailContent,
                Files = work.WorkFiles?.Select(f => f.ToWorkFileResponse()).ToList() 
                    ?? new List<WorkFileResponse>()
            };

            return ApiResponse<BlindWorkDetailResponse>.Ok(response);
        }

        #endregion

        #region 盲审编号

        /// <summary>
        /// 生成盲审编号
        /// </summary>
        public async Task<ApiResponse<int>> GenerateBlindReviewCodesAsync(int competitionId)
        {
            var works = await _context.Works
                .Where(w => w.CompetitionId == competitionId && 
                    w.Status >= (int)WorkStatus.Submitted &&
                    string.IsNullOrEmpty(w.BlindReviewCode))
                .OrderBy(w => w.Id)
                .ToListAsync();

            if (!works.Any())
            {
                return ApiResponse<int>.Ok(0, "没有需要生成盲审编号的作品");
            }

            var count = 0;
            for (var i = 0; i < works.Count; i++)
            {
                works[i].BlindReviewCode = $"{competitionId}-{(i + 1):D3}";
                count++;
            }

            await _context.SaveChangesAsync();

            return ApiResponse<int>.Ok(count, $"成功生成{count}个作品的盲审编号");
        }

        #endregion

        #region 私有方法

        /// <summary>
        /// 获取作品详情响应
        /// </summary>
        private async Task<WorkDetailResponse> GetWorkDetailResponseAsync(int workId)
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
                throw new InvalidOperationException("作品不存在");
            }

            var response = new WorkDetailResponse
            {
                Id = work.Id,
                CompetitionId = work.CompetitionId,
                Competition = work.Competition?.ToCompetitionListResponse(),
                RegistrationId = work.RegistrationId,
                Registration = work.Registration?.ToRegistrationListResponse(),
                Title = work.Title,
                Description = work.Description,
                DetailContent = work.DetailContent,
                BlindReviewCode = work.BlindReviewCode,
                Status = work.Status,
                StatusName = ((WorkStatus)work.Status).GetStatusName(),
                Files = work.WorkFiles?.Select(f => f.ToWorkFileResponse()).ToList() 
                    ?? new List<WorkFileResponse>(),
                SubmittedAt = work.SubmittedAt,
                UpdatedAt = work.UpdatedAt,
                CreatedAt = work.CreatedAt
            };

            if (work.FinalScore != null)
            {
                response.ScoreResult = new WorkScoreResult
                {
                    AverageScore = work.FinalScore.AverageScore,
                    TrimmedAverageScore = work.FinalScore.TrimmedAverageScore,
                    Rank = work.FinalScore.Rank,
                    JudgeCount = work.FinalScore.JudgeCount,
                    MaxScore = work.FinalScore.MaxScore,
                    MinScore = work.FinalScore.MinScore
                };
            }

            if (work.AwardRecord != null && work.AwardRecord.IsPublished)
            {
                response.AwardResult = new WorkAwardResult
                {
                    AwardName = work.AwardRecord.AwardSetting?.AwardName ?? string.Empty,
                    AwardLevel = work.AwardRecord.AwardSetting?.AwardLevel ?? 999,
                    FinalRank = work.AwardRecord.FinalRank,
                    FinalScore = work.AwardRecord.FinalScore,
                    CertificateNumber = work.AwardRecord.CertificateNumber,
                    IsPublished = work.AwardRecord.IsPublished
                };
            }

            return response;
        }

        #endregion
    }
}
