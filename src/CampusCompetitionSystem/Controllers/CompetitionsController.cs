using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using CampusCompetitionSystem.Core.DTOs;
using CampusCompetitionSystem.Core.Entities;
using CampusCompetitionSystem.Core.Interfaces;

namespace CampusCompetitionSystem.Controllers
{
    /// <summary>
    /// 赛事控制器 - 处理赛事相关操作
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class CompetitionsController : ControllerBase
    {
        private readonly ICompetitionService _competitionService;
        private readonly IAuthService _authService;
        private readonly ILogger<CompetitionsController> _logger;

        public CompetitionsController(
            ICompetitionService competitionService,
            IAuthService authService,
            ILogger<CompetitionsController> logger)
        {
            _competitionService = competitionService;
            _authService = authService;
            _logger = logger;
        }

        #region 赛事查询（公开）

        /// <summary>
        /// 获取赛事列表（分页）
        /// </summary>
        /// <param name="query">分页查询参数</param>
        /// <param name="status">状态过滤</param>
        /// <param name="category">类型过滤</param>
        /// <returns>赛事列表</returns>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<CompetitionListResponse>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetList(
            [FromQuery] PagingQuery query,
            [FromQuery] int? status = null,
            [FromQuery] string? category = null)
        {
            var result = await _competitionService.GetListAsync(query, status, category);
            return Ok(result);
        }

        /// <summary>
        /// 获取赛事详情
        /// </summary>
        /// <param name="id">赛事ID</param>
        /// <returns>赛事详情</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<CompetitionDetailResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<CompetitionDetailResponse>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            var userId = GetCurrentUserId();
            var result = await _competitionService.GetByIdAsync(id, userId);

            if (!result.Success)
            {
                return NotFound(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// 获取赛事的评分标准
        /// </summary>
        /// <param name="id">赛事ID</param>
        /// <returns>评分标准列表</returns>
        [HttpGet("{id}/scoring-criteria")]
        [ProducesResponseType(typeof(ApiResponse<List<ScoringCriterionResponse>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetScoringCriteria(int id)
        {
            var result = await _competitionService.GetScoringCriteriaAsync(id);
            return Ok(result);
        }

        #endregion

        #region 赛事管理（需要组织者或管理员权限）

        /// <summary>
        /// 获取我组织的赛事列表
        /// </summary>
        /// <param name="query">分页查询参数</param>
        /// <returns>赛事列表</returns>
        [HttpGet("my")]
        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.Organizer}")]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<CompetitionListResponse>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMyCompetitions([FromQuery] PagingQuery query)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await _competitionService.GetMyOrganizedAsync(userId.Value, query);
            return Ok(result);
        }

        /// <summary>
        /// 创建赛事
        /// </summary>
        /// <param name="request">创建请求</param>
        /// <returns>赛事详情</returns>
        [HttpPost]
        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.Organizer}")]
        [ProducesResponseType(typeof(ApiResponse<CompetitionDetailResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<CompetitionDetailResponse>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreateCompetitionRequest request)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            _logger.LogInformation("用户 {UserId} 创建赛事: {Title}", userId, request.Title);

            var result = await _competitionService.CreateAsync(request, userId.Value);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// 更新赛事
        /// </summary>
        /// <param name="id">赛事ID</param>
        /// <param name="request">更新请求</param>
        /// <returns>赛事详情</returns>
        [HttpPut("{id}")]
        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.Organizer}")]
        [ProducesResponseType(typeof(ApiResponse<CompetitionDetailResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<CompetitionDetailResponse>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<CompetitionDetailResponse>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateCompetitionRequest request)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await _competitionService.UpdateAsync(id, request, userId.Value);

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
        /// 删除赛事
        /// </summary>
        /// <param name="id">赛事ID</param>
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

            var result = await _competitionService.DeleteAsync(id, userId.Value);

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
        /// 发布赛事
        /// </summary>
        /// <param name="id">赛事ID</param>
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

            var result = await _competitionService.PublishAsync(id, userId.Value);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// 取消赛事
        /// </summary>
        /// <param name="id">赛事ID</param>
        /// <returns>操作结果</returns>
        [HttpPost("{id}/cancel")]
        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.Organizer}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Cancel(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await _competitionService.CancelAsync(id, userId.Value);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        #endregion

        #region 评分标准管理

        /// <summary>
        /// 添加评分标准
        /// </summary>
        /// <param name="request">创建请求</param>
        /// <returns>评分标准</returns>
        [HttpPost("scoring-criteria")]
        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.Organizer}")]
        [ProducesResponseType(typeof(ApiResponse<ScoringCriterionResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<ScoringCriterionResponse>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddScoringCriterion([FromBody] CreateScoringCriterionRequest request)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await _competitionService.AddScoringCriterionAsync(request, userId.Value);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// 更新评分标准
        /// </summary>
        /// <param name="id">评分标准ID</param>
        /// <param name="request">更新请求</param>
        /// <returns>评分标准</returns>
        [HttpPut("scoring-criteria/{id}")]
        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.Organizer}")]
        [ProducesResponseType(typeof(ApiResponse<ScoringCriterionResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<ScoringCriterionResponse>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateScoringCriterion(int id, [FromBody] CreateScoringCriterionRequest request)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await _competitionService.UpdateScoringCriterionAsync(id, request, userId.Value);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// 删除评分标准
        /// </summary>
        /// <param name="id">评分标准ID</param>
        /// <returns>操作结果</returns>
        [HttpDelete("scoring-criteria/{id}")]
        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.Organizer}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DeleteScoringCriterion(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await _competitionService.DeleteScoringCriterionAsync(id, userId.Value);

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
