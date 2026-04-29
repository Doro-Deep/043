using Microsoft.EntityFrameworkCore;
using CampusCompetitionSystem.Core.DTOs;
using CampusCompetitionSystem.Core.Entities;
using CampusCompetitionSystem.Core.Extensions;
using CampusCompetitionSystem.Core.Interfaces;
using CampusCompetitionSystem.Infrastructure.Data;

namespace CampusCompetitionSystem.Infrastructure.Services
{
    /// <summary>
    /// 公告服务实现
    /// </summary>
    public class AnnouncementService : IAnnouncementService
    {
        private readonly AppDbContext _context;
        private readonly IAuthService _authService;
        private readonly ILogger<AnnouncementService> _logger;

        public AnnouncementService(
            AppDbContext context,
            IAuthService authService,
            ILogger<AnnouncementService> logger)
        {
            _context = context;
            _authService = authService;
            _logger = logger;
        }

        #region 公告管理

        /// <summary>
        /// 创建公告
        /// </summary>
        public async Task<ApiResponse<AnnouncementDetailResponse>> CreateAsync(
            CreateAnnouncementRequest request, int publisherId)
        {
            if (request.CompetitionId.HasValue)
            {
                var isOrganizer = await _authService.VerifyCompetitionOrganizerAsync(
                    publisherId, request.CompetitionId.Value);

                var isAdmin = await _authService.VerifyRoleAsync(publisherId, SystemRoles.Admin);

                if (!isOrganizer && !isAdmin)
                {
                    return ApiResponse<AnnouncementDetailResponse>.Fail(
                        "没有权限发布该赛事的公告", 403);
                }
            }
            else
            {
                var isAdmin = await _authService.VerifyRoleAsync(publisherId, SystemRoles.Admin);

                if (!isAdmin)
                {
                    return ApiResponse<AnnouncementDetailResponse>.Fail(
                        "只有管理员可以发布系统公告", 403);
                }
            }

            var now = DateTime.Now;
            var announcement = new ProgressAnnouncement
            {
                CompetitionId = request.CompetitionId,
                Title = request.Title,
                Content = request.Content,
                Type = request.Type,
                IsTop = request.IsTop,
                IsPublished = request.PublishNow,
                PublishedAt = request.PublishNow ? now : null,
                PublisherId = publisherId,
                CreatedAt = now,
                UpdatedAt = now
            };

            _context.ProgressAnnouncements.Add(announcement);
            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "用户 {PublisherId} 创建公告: {Title}",
                publisherId, request.Title);

            var response = await GetAnnouncementDetailResponseAsync(announcement.Id);
            return ApiResponse<AnnouncementDetailResponse>.Ok(response, "公告创建成功");
        }

        /// <summary>
        /// 更新公告
        /// </summary>
        public async Task<ApiResponse<AnnouncementDetailResponse>> UpdateAsync(
            int announcementId, UpdateAnnouncementRequest request, int userId)
        {
            var announcement = await _context.ProgressAnnouncements
                .FirstOrDefaultAsync(a => a.Id == announcementId);

            if (announcement == null)
            {
                return ApiResponse<AnnouncementDetailResponse>.Fail("公告不存在", 404);
            }

            if (announcement.PublisherId != userId)
            {
                var isAdmin = await _authService.VerifyRoleAsync(userId, SystemRoles.Admin);
                if (!isAdmin)
                {
                    return ApiResponse<AnnouncementDetailResponse>.Fail(
                        "没有权限修改该公告", 403);
                }
            }

            if (!string.IsNullOrEmpty(request.Title))
                announcement.Title = request.Title;

            if (request.Content != null)
                announcement.Content = request.Content;

            if (request.Type.HasValue)
                announcement.Type = request.Type.Value;

            if (request.IsTop.HasValue)
                announcement.IsTop = request.IsTop.Value;

            announcement.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            var response = await GetAnnouncementDetailResponseAsync(announcement.Id);
            return ApiResponse<AnnouncementDetailResponse>.Ok(response, "公告更新成功");
        }

        /// <summary>
        /// 删除公告
        /// </summary>
        public async Task<ApiResponse<bool>> DeleteAsync(int announcementId, int userId)
        {
            var announcement = await _context.ProgressAnnouncements
                .FirstOrDefaultAsync(a => a.Id == announcementId);

            if (announcement == null)
            {
                return ApiResponse<bool>.Fail("公告不存在", 404);
            }

            if (announcement.PublisherId != userId)
            {
                var isAdmin = await _authService.VerifyRoleAsync(userId, SystemRoles.Admin);
                if (!isAdmin)
                {
                    return ApiResponse<bool>.Fail("没有权限删除该公告", 403);
                }
            }

            _context.ProgressAnnouncements.Remove(announcement);
            await _context.SaveChangesAsync();

            return ApiResponse<bool>.Ok(true, "公告删除成功");
        }

        /// <summary>
        /// 发布公告
        /// </summary>
        public async Task<ApiResponse<bool>> PublishAsync(int announcementId, int userId)
        {
            var announcement = await _context.ProgressAnnouncements
                .FirstOrDefaultAsync(a => a.Id == announcementId);

            if (announcement == null)
            {
                return ApiResponse<bool>.Fail("公告不存在", 404);
            }

            if (announcement.PublisherId != userId)
            {
                var isAdmin = await _authService.VerifyRoleAsync(userId, SystemRoles.Admin);
                if (!isAdmin)
                {
                    return ApiResponse<bool>.Fail("没有权限发布该公告", 403);
                }
            }

            if (announcement.IsPublished)
            {
                return ApiResponse<bool>.Ok(true, "公告已发布");
            }

            announcement.IsPublished = true;
            announcement.PublishedAt = DateTime.Now;
            announcement.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return ApiResponse<bool>.Ok(true, "公告发布成功");
        }

        /// <summary>
        /// 取消发布
        /// </summary>
        public async Task<ApiResponse<bool>> UnpublishAsync(int announcementId, int userId)
        {
            var announcement = await _context.ProgressAnnouncements
                .FirstOrDefaultAsync(a => a.Id == announcementId);

            if (announcement == null)
            {
                return ApiResponse<bool>.Fail("公告不存在", 404);
            }

            if (announcement.PublisherId != userId)
            {
                var isAdmin = await _authService.VerifyRoleAsync(userId, SystemRoles.Admin);
                if (!isAdmin)
                {
                    return ApiResponse<bool>.Fail("没有权限取消发布该公告", 403);
                }
            }

            if (!announcement.IsPublished)
            {
                return ApiResponse<bool>.Ok(true, "公告未发布");
            }

            announcement.IsPublished = false;
            announcement.PublishedAt = null;
            announcement.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return ApiResponse<bool>.Ok(true, "公告已取消发布");
        }

        #endregion

        #region 公告查询

        /// <summary>
        /// 获取公告列表（分页）
        /// </summary>
        public async Task<ApiResponse<PagedResult<AnnouncementListResponse>>> GetListAsync(
            PagingQuery query, int? competitionId = null, int? type = null, bool onlyPublished = true)
        {
            var queryable = _context.ProgressAnnouncements
                .Include(a => a.Competition)
                .Include(a => a.Publisher)
                .AsQueryable();

            if (onlyPublished)
            {
                queryable = queryable.Where(a => a.IsPublished);
            }

            if (competitionId.HasValue)
            {
                queryable = queryable.Where(a => a.CompetitionId == competitionId.Value);
            }
            else
            {
                queryable = queryable.Where(a => a.CompetitionId == null);
            }

            if (type.HasValue)
            {
                queryable = queryable.Where(a => a.Type == type.Value);
            }

            if (!string.IsNullOrEmpty(query.Keyword))
            {
                queryable = queryable.Where(a => 
                    a.Title.Contains(query.Keyword) ||
                    a.Content.Contains(query.Keyword));
            }

            var totalCount = await queryable.CountAsync();

            queryable = queryable
                .OrderByDescending(a => a.IsTop)
                .ThenByDescending(a => a.PublishedAt)
                .ThenByDescending(a => a.CreatedAt);

            var items = await queryable
                .Skip((query.PageIndex - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(a => a.ToAnnouncementListResponse())
                .ToListAsync();

            var result = new PagedResult<AnnouncementListResponse>
            {
                Items = items,
                TotalCount = totalCount,
                PageIndex = query.PageIndex,
                PageSize = query.PageSize
            };

            return ApiResponse<PagedResult<AnnouncementListResponse>>.Ok(result);
        }

        /// <summary>
        /// 获取赛事的公告列表
        /// </summary>
        public async Task<ApiResponse<List<AnnouncementListResponse>>> GetByCompetitionAsync(
            int competitionId, bool onlyPublished = true)
        {
            var queryable = _context.ProgressAnnouncements
                .Include(a => a.Competition)
                .Include(a => a.Publisher)
                .Where(a => a.CompetitionId == competitionId)
                .AsQueryable();

            if (onlyPublished)
            {
                queryable = queryable.Where(a => a.IsPublished);
            }

            var announcements = await queryable
                .OrderByDescending(a => a.IsTop)
                .ThenByDescending(a => a.PublishedAt)
                .ToListAsync();

            var responses = announcements.Select(a => a.ToAnnouncementListResponse()).ToList();
            return ApiResponse<List<AnnouncementListResponse>>.Ok(responses);
        }

        /// <summary>
        /// 获取公告详情
        /// </summary>
        public async Task<ApiResponse<AnnouncementDetailResponse>> GetByIdAsync(
            int announcementId, int? userId = null)
        {
            var announcement = await _context.ProgressAnnouncements
                .Include(a => a.Competition)
                .Include(a => a.Publisher)
                .FirstOrDefaultAsync(a => a.Id == announcementId);

            if (announcement == null)
            {
                return ApiResponse<AnnouncementDetailResponse>.Fail("公告不存在", 404);
            }

            if (!announcement.IsPublished)
            {
                if (!userId.HasValue)
                {
                    return ApiResponse<AnnouncementDetailResponse>.Fail("公告不存在或未发布", 404);
                }

                var isPublisher = announcement.PublisherId == userId.Value;
                var isAdmin = await _authService.VerifyRoleAsync(userId.Value, SystemRoles.Admin);

                if (!isPublisher && !isAdmin)
                {
                    return ApiResponse<AnnouncementDetailResponse>.Fail("公告不存在或未发布", 404);
                }
            }

            var response = await GetAnnouncementDetailResponseAsync(announcementId);
            return ApiResponse<AnnouncementDetailResponse>.Ok(response);
        }

        /// <summary>
        /// 获取置顶公告
        /// </summary>
        public async Task<ApiResponse<List<AnnouncementListResponse>>> GetTopAnnouncementsAsync(int limit = 5)
        {
            var announcements = await _context.ProgressAnnouncements
                .Include(a => a.Competition)
                .Include(a => a.Publisher)
                .Where(a => a.IsPublished && a.IsTop && a.CompetitionId == null)
                .OrderByDescending(a => a.PublishedAt)
                .Take(limit)
                .ToListAsync();

            var responses = announcements.Select(a => a.ToAnnouncementListResponse()).ToList();
            return ApiResponse<List<AnnouncementListResponse>>.Ok(responses);
        }

        #endregion

        #region 私有方法

        /// <summary>
        /// 获取公告详情响应
        /// </summary>
        private async Task<AnnouncementDetailResponse> GetAnnouncementDetailResponseAsync(int announcementId)
        {
            var announcement = await _context.ProgressAnnouncements
                .Include(a => a.Competition)
                .Include(a => a.Publisher)
                .FirstOrDefaultAsync(a => a.Id == announcementId);

            if (announcement == null)
            {
                throw new InvalidOperationException("公告不存在");
            }

            return new AnnouncementDetailResponse
            {
                Id = announcement.Id,
                CompetitionId = announcement.CompetitionId,
                Competition = announcement.Competition?.ToCompetitionListResponse(),
                Title = announcement.Title,
                Content = announcement.Content,
                Type = announcement.Type,
                TypeName = ((AnnouncementType)announcement.Type).GetTypeName(),
                IsTop = announcement.IsTop,
                IsPublished = announcement.IsPublished,
                PublishedAt = announcement.PublishedAt,
                Publisher = announcement.Publisher?.ToUserInfoResponse(),
                SortOrder = announcement.SortOrder,
                CreatedAt = announcement.CreatedAt,
                UpdatedAt = announcement.UpdatedAt
            };
        }

        #endregion
    }
}
