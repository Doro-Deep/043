using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using CampusCompetitionSystem.Core.DTOs;
using CampusCompetitionSystem.Core.Entities;
using CampusCompetitionSystem.Core.Interfaces;

namespace CampusCompetitionSystem.Controllers
{
    /// <summary>
    /// 作品控制器 - 处理作品相关操作
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class WorksController : ControllerBase
    {
        private readonly IWorkService _workService;
        private readonly ILogger<WorksController> _logger;

        public WorksController(
            IWorkService workService,
            ILogger<WorksController> logger)
        {
            _workService = workService;
            _logger = logger;
        }

        #region 我的作品（学生）

        /// <summary>
        /// 获取我的作品列表
        /// </summary>
        /// <param name="query">分页查询参数</param>
        /// <param name="competitionId">赛事ID过滤</param>
        /// <returns>作品列表</returns>
        [HttpGet("my")]
        [Authorize(Roles = SystemRoles.Student)]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<WorkListResponse>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMyWorks(
            [FromQuery] PagingQuery query,
            [FromQuery] int? competitionId = null)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await _workService.GetMyWorksAsync(userId.Value, query, competitionId);
            return Ok(result);
        }

        /// <summary>
        /// 创建/保存作品草稿
        /// </summary>
        /// <param name="request">保存请求</param>
        /// <returns>作品详情</returns>
        [HttpPost]
        [Authorize(Roles = SystemRoles.Student)]
        [ProducesResponseType(typeof(ApiResponse<WorkDetailResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<WorkDetailResponse>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateDraft([FromBody] SaveWorkRequest request)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            _logger.LogInformation("用户 {UserId} 创建作品草稿", userId);

            var result = await _workService.SaveDraftAsync(request, userId.Value);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// 更新作品
        /// </summary>
        /// <param name="id">作品ID</param>
        /// <param name="request">保存请求</param>
        /// <returns>作品详情</returns>
        [HttpPut("{id}")]
        [Authorize(Roles = SystemRoles.Student)]
        [ProducesResponseType(typeof(ApiResponse<WorkDetailResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<WorkDetailResponse>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Update(int id, [FromBody] SaveWorkRequest request)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await _workService.UpdateAsync(id, request, userId.Value);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// 提交作品
        /// </summary>
        /// <param name="id">作品ID</param>
        /// <returns>操作结果</returns>
        [HttpPost("{id}/submit")]
        [Authorize(Roles = SystemRoles.Student)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Submit(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            _logger.LogInformation("用户 {UserId} 提交作品 {WorkId}", userId, id);

            var result = await _workService.SubmitAsync(id, userId.Value);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// 撤回作品
        /// </summary>
        /// <param name="id">作品ID</param>
        /// <returns>操作结果</returns>
        [HttpPost("{id}/withdraw")]
        [Authorize(Roles = SystemRoles.Student)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Withdraw(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await _workService.WithdrawAsync(id, userId.Value);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// 删除作品
        /// </summary>
        /// <param name="id">作品ID</param>
        /// <returns>操作结果</returns>
        [HttpDelete("{id}")]
        [Authorize(Roles = SystemRoles.Student)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await _workService.DeleteAsync(id, userId.Value);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        #endregion

        #region 文件上传

        /// <summary>
        /// 上传作品文件
        /// </summary>
        /// <param name="id">作品ID</param>
        /// <param name="file">文件</param>
        /// <param name="description">文件描述</param>
        /// <returns>文件信息</returns>
        [HttpPost("{id}/files")]
        [Authorize(Roles = SystemRoles.Student)]
        [ProducesResponseType(typeof(ApiResponse<WorkFileResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<WorkFileResponse>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UploadFile(
            int id, 
            IFormFile file, 
            [FromQuery] string? description = null)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            if (file == null || file.Length == 0)
            {
                return BadRequest(ApiResponse<WorkFileResponse>.Fail("请选择要上传的文件", 400));
            }

            _logger.LogInformation(
                "用户 {UserId} 上传文件到作品 {WorkId}: {FileName}", 
                userId, id, file.FileName);

            var result = await _workService.UploadFileAsync(id, file, userId.Value, description);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// 删除作品文件
        /// </summary>
        /// <param name="id">作品ID</param>
        /// <param name="fileId">文件ID</param>
        /// <returns>操作结果</returns>
        [HttpDelete("{id}/files/{fileId}")]
        [Authorize(Roles = SystemRoles.Student)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DeleteFile(int id, int fileId)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await _workService.DeleteFileAsync(fileId, userId.Value);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        #endregion

        #region 作品查询

        /// <summary>
        /// 获取作品详情
        /// </summary>
        /// <param name="id">作品ID</param>
        /// <returns>作品详情</returns>
        [HttpGet("{id}")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<WorkDetailResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<WorkDetailResponse>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await _workService.GetByIdAsync(id, userId.Value);

            if (!result.Success)
            {
                return NotFound(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// 获取赛事的作品列表（组织者查看）
        /// </summary>
        /// <param name="competitionId">赛事ID</param>
        /// <param name="query">分页查询参数</param>
        /// <param name="status">状态过滤</param>
        /// <returns>作品列表</returns>
        [HttpGet("by-competition/{competitionId}")]
        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.Organizer}")]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<WorkListResponse>>), StatusCodes.Status200OK)]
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

            var result = await _workService.GetByCompetitionAsync(competitionId, query, status, userId.Value);
            return Ok(result);
        }

        #endregion

        #region 盲审编号

        /// <summary>
        /// 生成盲审编号
        /// </summary>
        /// <param name="competitionId">赛事ID</param>
        /// <returns>操作结果</returns>
        [HttpPost("generate-blind-codes/{competitionId}")]
        [Authorize(Roles = $"{SystemRoles.Admin},{SystemRoles.Organizer}")]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GenerateBlindReviewCodes(int competitionId)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await _workService.GenerateBlindReviewCodesAsync(competitionId);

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
