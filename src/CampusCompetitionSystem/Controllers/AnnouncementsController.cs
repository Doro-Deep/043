using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using CampusCompetitionSystem.Core.DTOs;
using CampusCompetitionSystem.Core.Entities;
using CampusCompetitionSystem.Core.Interfaces;

namespace CampusCompetitionSystem.Controllers
{
    /// <summary>
    /// 公告控制器 - 处理进度公示和公告发布
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AnnouncementsController : ControllerBase
    {
        private readonly IAnnouncementService _announcementService;
        private readonly ILogger<AnnouncementsController> _logger;

        public AnnouncementsController(
            IAnnouncementService announcementService,
            ILogger<AnnouncementsController> logger)
        {
            _announcementService = announcementService;
            _logger = logger;
        }

        #region 公告查询（公开）

        /// <summary>
        /// 获取系统公告列表（分页）
        /// </summary>
        /// <param name="query">分页查询参数</param>
        /// <param name="type">类型过滤</param>
        /// <returns>公告列表</returns>
        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<AnnouncementListResponse>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetList(
            [FromQuery] PagingQuery query,
            [FromQuery] int? type = null)
        {
            var result = await _announcementService.GetListAsync(query, null, type, true);
            return Ok(result);
        }

        /// <summary>
        /// 获取置顶公告
        /// </summary>
        /// <param name="limit">返回数量</param>
        /// <returns>公告列表</returns>
        [HttpGet("top")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<List<AnnouncementListResponse>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetTopAnnouncements([FromQuery] int limit = 5)
        {
            var result = await _announcementService.GetTopAnnouncementsAsync(limit);
            return Ok(result);
        }

        /// <summary>
        /// 获取赛事的公告列表
        /// </summary>
        /// <param name="competitionId">赛事ID</param>
        /// <returns>公告列表</returns>
        [HttpGet("by-competition/{competitionId}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<List<AnnouncementListResponse>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetByCompetition(int competitionId)
        {
            var result = await _announcementService.GetByCompetitionAsync(competitionId, true);
            return Ok(result);
        }

        /// <summary>
        /// 获取公告详情
        /// </summary>
        /// <param name="id">公告ID</param>
        /// <returns>公告详情</returns>
        [HttpGet("{id}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<AnnouncementDetailResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<AnnouncementDetailResponse>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            var userId = GetCurrentUserId();
            var result = await _announcementService.GetByIdAsync(id, userId);

            if (!result.Success)
            {
                return NotFound(result);
            }

            return Ok(result);
        }

        #endregion

        #region 公告管理（需要权限）

        /// <summary>
        /// 获取我发布的公告列表（包括未发布的）
        /// </summary>
        /// <param name="query">分页查询参数</param>
        /// <param name="competitionId">赛事ID过滤</param>
        /// <returns>公告列表</returns>
        [HttpGet("my")]
        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.Organizer}")]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<AnnouncementListResponse>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMyAnnouncements(
            [FromQuery] PagingQuery query,
            [FromQuery] int? competitionId = null)
        {
            var result = await _announcementService.GetListAsync(query, competitionId, null, false);
            return Ok(result);
        }

        /// <summary>
        /// 创建公告
        /// </summary>
        /// <param name="request">创建请求</param>
        /// <returns>公告详情</returns>
        [HttpPost]
        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.Organizer}")]
        [ProducesResponseType(typeof(ApiResponse<AnnouncementDetailResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<AnnouncementDetailResponse>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreateAnnouncementRequest request)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            _logger.LogInformation(
                "用户 {UserId} 创建公告: {Title}",
                userId, request.Title);

            var result = await _announcementService.CreateAsync(request, userId.Value);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// 更新公告
        /// </summary>
        /// <param name="id">公告ID</param>
        /// <param name="request">更新请求</param>
        /// <returns>公告详情</returns>
        [HttpPut("{id}")]
        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.Organizer}")]
        [ProducesResponseType(typeof(ApiResponse<AnnouncementDetailResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<AnnouncementDetailResponse>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<AnnouncementDetailResponse>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateAnnouncementRequest request)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await _announcementService.UpdateAsync(id, request, userId.Value);

            if (!result.Success)
            {
                if (result.ErrorCode == 404)
                {
                    return NotFound(result);
                }

                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// 删除公告
        /// </summary>
        /// <param name="id">公告ID</param>
        /// <returns>操作结果</returns>
        [HttpDelete("{id}")]
        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.Organizer}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await _announcementService.DeleteAsync(id, userId.Value);

            if (!result.Success)
            {
                if (result.ErrorCode == 404)
                {
                    return NotFound(result);
                }

                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// 发布公告
        /// </summary>
        /// <param name="id">公告ID</param>
        /// <returns>操作结果</returns>
        [HttpPost("{id}/publish")]
        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.Organizer}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Publish(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await _announcementService.PublishAsync(id, userId.Value);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// 取消发布公告
        /// </summary>
        /// <param name="id">公告ID</param>
        /// <returns>操作结果</returns>
        [HttpPost("{id}/unpublish")]
        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.Organizer}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Unpublish(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await _announcementService.UnpublishAsync(id, userId.Value);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        #endregion

        #region 辅助方法

        /// <summary>
        /// 获取当前登录用户ID
        /// </summary>
        private int? GetCurrentUserId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null || !int.TryParse(claim.Value, out var userId))
            {
                return null;
            }

            return userId;
        }

        #endregion
    }
}
