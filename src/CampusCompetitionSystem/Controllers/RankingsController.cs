using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using CampusCompetitionSystem.Core.DTOs;
using CampusCompetitionSystem.Core.Entities;
using CampusCompetitionSystem.Core.Interfaces;

namespace CampusCompetitionSystem.Controllers
{
    /// <summary>
    /// 排名控制器 - 处理排名计算、获奖评定等操作
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class RankingsController : ControllerBase
    {
        private readonly IRankingService _rankingService;
        private readonly ILogger<RankingsController> _logger;

        public RankingsController(
            IRankingService rankingService,
            ILogger<RankingsController> logger)
        {
            _rankingService = rankingService;
            _logger = logger;
        }

        #region 排名计算（组织者）

        /// <summary>
        /// 计算赛事排名
        /// </summary>
        /// <param name="competitionId">赛事ID</param>
        /// <param name="useTrimmedAverage">是否使用去掉最高分最低分的平均分</param>
        /// <returns>排名列表</returns>
        [HttpPost("calculate/{competitionId}")]
        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.Organizer}")]
        [ProducesResponseType(typeof(ApiResponse<List<RankingResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<List<RankingResponse>>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CalculateRanking(
            int competitionId, 
            [FromQuery] bool useTrimmedAverage = true)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            _logger.LogInformation("用户 {UserId} 开始计算赛事 {CompetitionId} 的排名", userId, competitionId);

            var result = await _rankingService.CalculateRankingAsync(competitionId, useTrimmedAverage);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// 批量计算所有作品的最终评分
        /// </summary>
        /// <param name="competitionId">赛事ID</param>
        /// <returns>操作结果</returns>
        [HttpPost("calculate-scores/{competitionId}")]
        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.Organizer}")]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CalculateAllFinalScores(int competitionId)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await _rankingService.CalculateAllFinalScoresAsync(competitionId);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        #endregion

        #region 排名查询

        /// <summary>
        /// 获取赛事排名（已计算好的）
        /// </summary>
        /// <param name="competitionId">赛事ID</param>
        /// <param name="query">分页查询参数</param>
        /// <returns>排名列表</returns>
        [HttpGet("{competitionId}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<RankingResponse>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetRanking(
            int competitionId, 
            [FromQuery] PagingQuery query)
        {
            var result = await _rankingService.GetRankingAsync(competitionId, query);
            return Ok(result);
        }

        #endregion

        #region 奖项设置管理

        /// <summary>
        /// 获取赛事的奖项设置列表
        /// </summary>
        /// <param name="competitionId">赛事ID</param>
        /// <returns>奖项设置列表</returns>
        [HttpGet("award-settings/{competitionId}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<List<AwardSettingResponse>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAwardSettings(int competitionId)
        {
            var result = await _rankingService.GetAwardSettingsAsync(competitionId);
            return Ok(result);
        }

        /// <summary>
        /// 创建奖项设置
        /// </summary>
        /// <param name="request">创建请求</param>
        /// <returns>奖项设置</returns>
        [HttpPost("award-settings")]
        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.Organizer}")]
        [ProducesResponseType(typeof(ApiResponse<AwardSettingResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<AwardSettingResponse>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateAwardSetting([FromBody] CreateAwardSettingRequest request)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await _rankingService.CreateAwardSettingAsync(request, userId.Value);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// 更新奖项设置
        /// </summary>
        /// <param name="id">设置ID</param>
        /// <param name="request">更新请求</param>
        /// <returns>奖项设置</returns>
        [HttpPut("award-settings/{id}")]
        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.Organizer}")]
        [ProducesResponseType(typeof(ApiResponse<AwardSettingResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<AwardSettingResponse>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateAwardSetting(int id, [FromBody] CreateAwardSettingRequest request)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await _rankingService.UpdateAwardSettingAsync(id, request, userId.Value);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// 删除奖项设置
        /// </summary>
        /// <param name="id">设置ID</param>
        /// <returns>操作结果</returns>
        [HttpDelete("award-settings/{id}")]
        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.Organizer}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DeleteAwardSetting(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await _rankingService.DeleteAwardSettingAsync(id, userId.Value);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        #endregion

        #region 获奖评定

        /// <summary>
        /// 自动评定获奖
        /// </summary>
        /// <param name="competitionId">赛事ID</param>
        /// <returns>操作结果</returns>
        [HttpPost("auto-award/{competitionId}")]
        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.Organizer}")]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AutoAward(int competitionId)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            _logger.LogInformation("用户 {UserId} 开始自动评定赛事 {CompetitionId} 的获奖", userId, competitionId);

            var result = await _rankingService.AutoAwardAsync(competitionId, userId.Value);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// 手动调整获奖
        /// </summary>
        /// <param name="workId">作品ID</param>
        /// <param name="awardSettingId">奖项设置ID</param>
        /// <returns>操作结果</returns>
        [HttpPost("manual-award")]
        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.Organizer}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ManualAward(
            [FromQuery] int workId, 
            [FromQuery] int awardSettingId)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await _rankingService.ManualAwardAsync(workId, awardSettingId, userId.Value);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// 取消获奖
        /// </summary>
        /// <param name="awardRecordId">获奖记录ID</param>
        /// <returns>操作结果</returns>
        [HttpPost("cancel-award/{awardRecordId}")]
        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.Organizer}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CancelAward(int awardRecordId)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await _rankingService.CancelAwardAsync(awardRecordId, userId.Value);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// 公示获奖结果
        /// </summary>
        /// <param name="competitionId">赛事ID</param>
        /// <returns>操作结果</returns>
        [HttpPost("publish-awards/{competitionId}")]
        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.Organizer}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> PublishAwardResult(int competitionId)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await _rankingService.PublishAwardResultAsync(competitionId, userId.Value);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        #endregion

        #region 获奖查询

        /// <summary>
        /// 获取赛事获奖列表
        /// </summary>
        /// <param name="competitionId">赛事ID</param>
        /// <param name="onlyPublished">是否只显示已公示的</param>
        /// <returns>获奖列表</returns>
        [HttpGet("awards/{competitionId}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<List<AwardRecordResponse>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAwardRecords(
            int competitionId, 
            [FromQuery] bool onlyPublished = true)
        {
            var result = await _rankingService.GetAwardRecordsAsync(competitionId, onlyPublished);
            return Ok(result);
        }

        /// <summary>
        /// 获取我的获奖记录
        /// </summary>
        /// <param name="query">分页查询参数</param>
        /// <returns>获奖列表</returns>
        [HttpGet("my-awards")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<AwardRecordResponse>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMyAwards([FromQuery] PagingQuery query)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await _rankingService.GetMyAwardsAsync(userId.Value, query);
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
