using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using CampusCompetitionSystem.Core.DTOs;
using CampusCompetitionSystem.Core.Entities;
using CampusCompetitionSystem.Core.Interfaces;

namespace CampusCompetitionSystem.Controllers
{
    /// <summary>
    /// 评委控制器 - 处理评委分组、作品分配、评分等操作
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class JudgesController : ControllerBase
    {
        private readonly IJudgeService _judgeService;
        private readonly IRankingService _rankingService;
        private readonly IWorkService _workService;
        private readonly ILogger<JudgesController> _logger;

        public JudgesController(
            IJudgeService judgeService,
            IRankingService rankingService,
            IWorkService workService,
            ILogger<JudgesController> logger)
        {
            _judgeService = judgeService;
            _rankingService = rankingService;
            _workService = workService;
            _logger = logger;
        }

        #region 评委分组管理（组织者）

        /// <summary>
        /// 获取赛事的评委分组列表
        /// </summary>
        /// <param name="competitionId">赛事ID</param>
        /// <returns>分组列表</returns>
        [HttpGet("groups/by-competition/{competitionId}")]
        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.Organizer}")]
        [ProducesResponseType(typeof(ApiResponse<List<JudgeGroupResponse>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetGroupsByCompetition(int competitionId)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await _judgeService.GetGroupsByCompetitionAsync(competitionId, userId.Value);
            return Ok(result);
        }

        /// <summary>
        /// 获取评委分组详情
        /// </summary>
        /// <param name="groupId">分组ID</param>
        /// <returns>分组详情</returns>
        [HttpGet("groups/{groupId}")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<JudgeGroupDetailResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<JudgeGroupDetailResponse>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetGroupById(int groupId)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await _judgeService.GetGroupByIdAsync(groupId, userId.Value);

            if (!result.Success)
            {
                return NotFound(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// 创建评委分组
        /// </summary>
        /// <param name="request">创建请求</param>
        /// <returns>分组详情</returns>
        [HttpPost("groups")]
        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.Organizer}")]
        [ProducesResponseType(typeof(ApiResponse<JudgeGroupDetailResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<JudgeGroupDetailResponse>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateGroup([FromBody] CreateJudgeGroupRequest request)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            _logger.LogInformation("用户 {UserId} 创建评委分组", userId);

            var result = await _judgeService.CreateGroupAsync(request, userId.Value);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// 更新评委分组
        /// </summary>
        /// <param name="groupId">分组ID</param>
        /// <param name="request">更新请求</param>
        /// <returns>分组详情</returns>
        [HttpPut("groups/{groupId}")]
        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.Organizer}")]
        [ProducesResponseType(typeof(ApiResponse<JudgeGroupDetailResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<JudgeGroupDetailResponse>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateGroup(int groupId, [FromBody] CreateJudgeGroupRequest request)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await _judgeService.UpdateGroupAsync(groupId, request, userId.Value);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// 删除评委分组
        /// </summary>
        /// <param name="groupId">分组ID</param>
        /// <returns>操作结果</returns>
        [HttpDelete("groups/{groupId}")]
        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.Organizer}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DeleteGroup(int groupId)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await _judgeService.DeleteGroupAsync(groupId, userId.Value);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// 添加评委到分组
        /// </summary>
        /// <param name="groupId">分组ID</param>
        /// <param name="request">添加请求</param>
        /// <returns>操作结果</returns>
        [HttpPost("groups/{groupId}/add-judges")]
        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.Organizer}")]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddJudgesToGroup(int groupId, [FromBody] AddJudgesToGroupRequest request)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await _judgeService.AddJudgesToGroupAsync(groupId, request, userId.Value);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// 从分组移除评委
        /// </summary>
        /// <param name="groupId">分组ID</param>
        /// <param name="judgeUserId">评委用户ID</param>
        /// <returns>操作结果</returns>
        [HttpDelete("groups/{groupId}/judges/{judgeUserId}")]
        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.Organizer}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RemoveJudgeFromGroup(int groupId, int judgeUserId)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await _judgeService.RemoveJudgeFromGroupAsync(groupId, judgeUserId, userId.Value);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        #endregion

        #region 作品分配（组织者）

        /// <summary>
        /// 自动分配作品到评委
        /// </summary>
        /// <param name="competitionId">赛事ID</param>
        /// <param name="request">分配参数</param>
        /// <returns>操作结果</returns>
        [HttpPost("assignments/auto/{competitionId}")]
        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.Organizer}")]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AutoAssignWorks(int competitionId, [FromBody] AutoAssignWorksRequest request)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            _logger.LogInformation("用户 {UserId} 开始自动分配作品", userId);

            var result = await _judgeService.AutoAssignWorksAsync(competitionId, request, userId.Value);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// 取消作品分配
        /// </summary>
        /// <param name="assignmentId">分配ID</param>
        /// <returns>操作结果</returns>
        [HttpDelete("assignments/{assignmentId}")]
        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.Organizer}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CancelAssignment(int assignmentId)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await _judgeService.CancelAssignmentAsync(assignmentId, userId.Value);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        #endregion

        #region 评委操作（评委）

        /// <summary>
        /// 获取我的待评分作品列表
        /// </summary>
        /// <param name="competitionId">赛事ID过滤</param>
        /// <param name="onlyPending">是否只显示未评分的</param>
        /// <returns>分配列表</returns>
        [HttpGet("my-assignments")]
        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.Judge}")]
        [ProducesResponseType(typeof(ApiResponse<List<JudgeAssignmentResponse>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMyAssignments(
            [FromQuery] int? competitionId = null,
            [FromQuery] bool onlyPending = true)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await _judgeService.GetMyAssignmentsAsync(userId.Value, competitionId, onlyPending);
            return Ok(result);
        }

        /// <summary>
        /// 获取盲审作品详情（隐藏作者信息）
        /// </summary>
        /// <param name="workId">作品ID</param>
        /// <returns>盲审作品详情</returns>
        [HttpGet("blind-work/{workId}")]
        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.Judge}")]
        [ProducesResponseType(typeof(ApiResponse<BlindWorkDetailResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<BlindWorkDetailResponse>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetBlindWorkDetail(int workId)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await _workService.GetBlindDetailAsync(workId, userId.Value);

            if (!result.Success)
            {
                return NotFound(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// 提交评分
        /// </summary>
        /// <param name="request">评分请求</param>
        /// <returns>操作结果</returns>
        [HttpPost("scores")]
        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.Judge}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> SubmitScore([FromBody] SubmitScoreRequest request)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            _logger.LogInformation("评委 {UserId} 提交作品 {WorkId} 的评分", userId, request.WorkId);

            var result = await _judgeService.SubmitScoreAsync(request, userId.Value);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// 获取我对某个作品的评分详情
        /// </summary>
        /// <param name="workId">作品ID</param>
        /// <returns>评分详情</returns>
        [HttpGet("my-score/{workId}")]
        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.Judge}")]
        [ProducesResponseType(typeof(ApiResponse<ScoreDetailResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMyScore(int workId)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await _judgeService.GetMyScoreAsync(workId, userId.Value);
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
