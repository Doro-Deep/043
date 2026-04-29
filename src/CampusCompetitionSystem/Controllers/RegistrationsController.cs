using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using CampusCompetitionSystem.Core.DTOs;
using CampusCompetitionSystem.Core.Entities;
using CampusCompetitionSystem.Core.Interfaces;

namespace CampusCompetitionSystem.Controllers
{
    /// <summary>
    /// 报名控制器 - 处理报名相关操作
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class RegistrationsController : ControllerBase
    {
        private readonly IRegistrationService _registrationService;
        private readonly ILogger<RegistrationsController> _logger;

        public RegistrationsController(
            IRegistrationService registrationService,
            ILogger<RegistrationsController> logger)
        {
            _registrationService = registrationService;
            _logger = logger;
        }

        #region 我的报名（学生）

        /// <summary>
        /// 获取我的报名列表
        /// </summary>
        /// <param name="query">分页查询参数</param>
        /// <param name="status">状态过滤</param>
        /// <returns>报名列表</returns>
        [HttpGet("my")]
        [Authorize(Roles = SystemRoles.Student)]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<RegistrationListResponse>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMyRegistrations(
            [FromQuery] PagingQuery query,
            [FromQuery] int? status = null)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await _registrationService.GetMyRegistrationsAsync(userId.Value, query, status);
            return Ok(result);
        }

        /// <summary>
        /// 检查我是否已报名某赛事
        /// </summary>
        /// <param name="competitionId">赛事ID</param>
        /// <returns>是否已报名</returns>
        [HttpGet("has-registered/{competitionId}")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<IActionResult> HasRegistered(int competitionId)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await _registrationService.HasRegisteredAsync(competitionId, userId.Value);
            return Ok(result);
        }

        /// <summary>
        /// 提交报名申请
        /// </summary>
        /// <param name="request">报名请求</param>
        /// <returns>报名详情</returns>
        [HttpPost]
        [Authorize(Roles = SystemRoles.Student)]
        [ProducesResponseType(typeof(ApiResponse<RegistrationDetailResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<RegistrationDetailResponse>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Submit([FromBody] SubmitRegistrationRequest request)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            _logger.LogInformation("用户 {UserId} 报名赛事 {CompetitionId}", userId, request.CompetitionId);

            var result = await _registrationService.SubmitAsync(request, userId.Value);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// 取消报名
        /// </summary>
        /// <param name="id">报名记录ID</param>
        /// <returns>操作结果</returns>
        [HttpPost("{id}/cancel")]
        [Authorize(Roles = SystemRoles.Student)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Cancel(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await _registrationService.CancelAsync(id, userId.Value);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// 添加团队成员
        /// </summary>
        /// <param name="id">报名记录ID</param>
        /// <param name="userIds">用户ID列表</param>
        /// <returns>操作结果</returns>
        [HttpPost("{id}/add-members")]
        [Authorize(Roles = SystemRoles.Student)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddTeamMembers(int id, [FromBody] List<int> userIds)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await _registrationService.AddTeamMembersAsync(id, userIds, userId.Value);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// 移除团队成员
        /// </summary>
        /// <param name="id">报名记录ID</param>
        /// <param name="teamMemberId">团队成员ID</param>
        /// <returns>操作结果</returns>
        [HttpDelete("{id}/members/{teamMemberId}")]
        [Authorize(Roles = SystemRoles.Student)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RemoveTeamMember(int id, int teamMemberId)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await _registrationService.RemoveTeamMemberAsync(id, teamMemberId, userId.Value);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        #endregion

        #region 报名审核（组织者）

        /// <summary>
        /// 获取赛事的报名列表
        /// </summary>
        /// <param name="competitionId">赛事ID</param>
        /// <param name="query">分页查询参数</param>
        /// <param name="status">状态过滤</param>
        /// <returns>报名列表</returns>
        [HttpGet("by-competition/{competitionId}")]
        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.Organizer}")]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<RegistrationListResponse>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetByCompetition(
            int competitionId,
            [FromQuery] PagingQuery query,
            [FromQuery] int? status = null)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await _registrationService.GetByCompetitionAsync(competitionId, query, status, userId.Value);
            return Ok(result);
        }

        /// <summary>
        /// 审核报名
        /// </summary>
        /// <param name="id">报名记录ID</param>
        /// <param name="request">审核请求</param>
        /// <returns>操作结果</returns>
        [HttpPost("{id}/review")]
        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.Organizer}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Review(int id, [FromBody] ReviewRegistrationRequest request)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            _logger.LogInformation(
                "用户 {UserId} 审核报名 {RegistrationId}, 状态: {Status}",
                userId, id, request.Status);

            var result = await _registrationService.ReviewAsync(id, request, userId.Value);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// 批量审核报名
        /// </summary>
        /// <param name="request">审核请求（包含报名ID列表）</param>
        /// <returns>操作结果</returns>
        [HttpPost("batch-review")]
        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.Organizer}")]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> BatchReview([FromBody] BatchReviewRequest request)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await _registrationService.BatchReviewAsync(
                request.RegistrationIds, 
                new ReviewRegistrationRequest 
                { 
                    Status = request.Status, 
                    ReviewComment = request.ReviewComment 
                }, 
                userId.Value);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        #endregion

        #region 报名详情

        /// <summary>
        /// 获取报名详情
        /// </summary>
        /// <param name="id">报名记录ID</param>
        /// <returns>报名详情</returns>
        [HttpGet("{id}")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<RegistrationDetailResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<RegistrationDetailResponse>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            var userId = GetCurrentUserId();
            var result = await _registrationService.GetByIdAsync(id, userId);

            if (!result.Success)
            {
                return NotFound(result);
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

    /// <summary>
    /// 批量审核请求
    /// </summary>
    public class BatchReviewRequest
    {
        /// <summary>
        /// 报名记录ID列表
        /// </summary>
        public List<int> RegistrationIds { get; set; } = new List<int>();

        /// <summary>
        /// 审核结果
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 审核意见
        /// </summary>
        public string? ReviewComment { get; set; }
    }
}
