using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using CampusCompetitionSystem.Core.DTOs;
using CampusCompetitionSystem.Core.Entities;
using CampusCompetitionSystem.Core.Interfaces;

namespace CampusCompetitionSystem.Controllers
{
    /// <summary>
    /// 归档控制器 - 处理资料归档和查询
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ArchiveController : ControllerBase
    {
        private readonly IArchiveService _archiveService;
        private readonly ILogger<ArchiveController> _logger;

        public ArchiveController(
            IArchiveService archiveService,
            ILogger<ArchiveController> logger)
        {
            _archiveService = archiveService;
            _logger = logger;
        }

        #region 归档查询（公开）

        /// <summary>
        /// 获取已归档的赛事列表（分页）
        /// </summary>
        /// <param name="query">分页查询参数</param>
        /// <param name="year">年份过滤</param>
        /// <param name="category">类型过滤</param>
        /// <param name="level">级别过滤</param>
        /// <returns>归档赛事列表</returns>
        [HttpGet("competitions")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<ArchivedCompetitionResponse>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetArchivedCompetitions(
            [FromQuery] PagingQuery query,
            [FromQuery] int? year = null,
            [FromQuery] string? category = null,
            [FromQuery] string? level = null)
        {
            var result = await _archiveService.GetArchivedCompetitionsAsync(
                query, year, category, level);
            return Ok(result);
        }

        /// <summary>
        /// 搜索归档赛事
        /// </summary>
        /// <param name="keyword">关键词</param>
        /// <param name="query">分页查询参数</param>
        /// <returns>归档赛事列表</returns>
        [HttpGet("competitions/search")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<ArchivedCompetitionResponse>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> SearchArchivedCompetitions(
            [FromQuery] string keyword,
            [FromQuery] PagingQuery query)
        {
            var result = await _archiveService.SearchArchivedCompetitionsAsync(keyword, query);
            return Ok(result);
        }

        /// <summary>
        /// 获取归档赛事详情
        /// </summary>
        /// <param name="id">赛事ID</param>
        /// <returns>归档赛事详情</returns>
        [HttpGet("competitions/{id}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<ArchivedCompetitionResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<ArchivedCompetitionResponse>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetArchivedCompetition(int id)
        {
            var result = await _archiveService.GetArchivedCompetitionAsync(id);

            if (!result.Success)
            {
                return NotFound(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// 获取归档作品详情
        /// </summary>
        /// <param name="id">作品ID</param>
        /// <returns>归档作品详情</returns>
        [HttpGet("works/{id}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<ArchivedWorkDetailResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<ArchivedWorkDetailResponse>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetArchivedWork(int id)
        {
            var result = await _archiveService.GetArchivedWorkAsync(id);

            if (!result.Success)
            {
                return NotFound(result);
            }

            return Ok(result);
        }

        #endregion

        #region 统计信息

        /// <summary>
        /// 获取归档统计信息
        /// </summary>
        /// <returns>统计信息</returns>
        [HttpGet("statistics")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<ArchiveStatistics>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetStatistics()
        {
            var result = await _archiveService.GetArchiveStatisticsAsync();
            return Ok(result);
        }

        /// <summary>
        /// 获取各年份赛事数量
        /// </summary>
        /// <returns>年度统计列表</returns>
        [HttpGet("yearly-statistics")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<List<YearlyStatistics>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetYearlyStatistics()
        {
            var result = await _archiveService.GetYearlyStatisticsAsync();
            return Ok(result);
        }

        #endregion

        #region 归档管理（需要权限）

        /// <summary>
        /// 归档赛事
        /// </summary>
        /// <param name="competitionId">赛事ID</param>
        /// <returns>操作结果</returns>
        [HttpPost("archive/{competitionId}")]
        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.Organizer}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ArchiveCompetition(int competitionId)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            _logger.LogInformation(
                "用户 {UserId} 归档赛事 {CompetitionId}",
                userId, competitionId);

            var result = await _archiveService.ArchiveCompetitionAsync(competitionId, userId.Value);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// 取消归档赛事
        /// </summary>
        /// <param name="competitionId">赛事ID</param>
        /// <returns>操作结果</returns>
        [HttpPost("unarchive/{competitionId}")]
        [Authorize(Roles = SystemRoles.Admin)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UnarchiveCompetition(int competitionId)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await _archiveService.UnarchiveCompetitionAsync(competitionId, userId.Value);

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
