using Microsoft.EntityFrameworkCore;
using CampusCompetitionSystem.Core.DTOs;
using CampusCompetitionSystem.Core.Entities;
using CampusCompetitionSystem.Core.Extensions;
using CampusCompetitionSystem.Core.Interfaces;
using CampusCompetitionSystem.Infrastructure.Data;

namespace CampusCompetitionSystem.Infrastructure.Services
{
    /// <summary>
    /// 评委服务实现
    /// </summary>
    public class JudgeService : IJudgeService
    {
        private readonly AppDbContext _context;
        private readonly IAuthService _authService;
        private readonly ILogger<JudgeService> _logger;

        public JudgeService(
            AppDbContext context,
            IAuthService authService,
            ILogger<JudgeService> logger)
        {
            _context = context;
            _authService = authService;
            _logger = logger;
        }

        #region 评委分组管理

        /// <summary>
        /// 创建评委分组
        /// </summary>
        public async Task<ApiResponse<JudgeGroupDetailResponse>> CreateGroupAsync(
            CreateJudgeGroupRequest request, int userId)
        {
            if (!await _authService.VerifyCompetitionOrganizerAsync(userId, request.CompetitionId))
            {
                return ApiResponse<JudgeGroupDetailResponse>.Fail("没有权限创建评委分组", 403);
            }

            var competition = await _context.Competitions.FindAsync(request.CompetitionId);
            if (competition == null)
            {
                return ApiResponse<JudgeGroupDetailResponse>.Fail("赛事不存在", 404);
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var group = new JudgeGroup
                {
                    CompetitionId = request.CompetitionId,
                    GroupName = request.GroupName,
                    Description = request.Description,
                    LeaderId = request.LeaderId,
                    CreatedAt = DateTime.Now
                };

                _context.JudgeGroups.Add(group);
                await _context.SaveChangesAsync();

                if (request.JudgeUserIds != null && request.JudgeUserIds.Any())
                {
                    foreach (var judgeUserId in request.JudgeUserIds)
                    {
                        var judge = await _context.Users
                            .Include(u => u.Role)
                            .FirstOrDefaultAsync(u => u.Id == judgeUserId);

                        if (judge == null)
                        {
                            await transaction.RollbackAsync();
                            return ApiResponse<JudgeGroupDetailResponse>.Fail(
                                $"用户ID {judgeUserId} 不存在", 404);
                        }

                        if (judge.Role?.RoleCode != SystemRoles.Judge && 
                            judge.Role?.RoleCode != SystemRoles.Admin)
                        {
                            await transaction.RollbackAsync();
                            return ApiResponse<JudgeGroupDetailResponse>.Fail(
                                $"用户 {judge.RealName} 不是评委角色", 400);
                        }

                        var member = new JudgeGroupMember
                        {
                            JudgeGroupId = group.Id,
                            UserId = judgeUserId,
                            CreatedAt = DateTime.Now
                        };

                        _context.JudgeGroupMembers.Add(member);
                    }

                    await _context.SaveChangesAsync();
                }

                await transaction.CommitAsync();

                var response = await GetGroupDetailResponseAsync(group.Id);
                return ApiResponse<JudgeGroupDetailResponse>.Ok(response, "评委分组创建成功");
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        /// <summary>
        /// 更新评委分组
        /// </summary>
        public async Task<ApiResponse<JudgeGroupDetailResponse>> UpdateGroupAsync(
            int groupId, CreateJudgeGroupRequest request, int userId)
        {
            var group = await _context.JudgeGroups.FindAsync(groupId);
            if (group == null)
            {
                return ApiResponse<JudgeGroupDetailResponse>.Fail("评委分组不存在", 404);
            }

            if (!await _authService.VerifyCompetitionOrganizerAsync(userId, group.CompetitionId))
            {
                return ApiResponse<JudgeGroupDetailResponse>.Fail("没有权限修改评委分组", 403);
            }

            group.GroupName = request.GroupName;
            group.Description = request.Description;
            group.LeaderId = request.LeaderId;

            await _context.SaveChangesAsync();

            var response = await GetGroupDetailResponseAsync(group.Id);
            return ApiResponse<JudgeGroupDetailResponse>.Ok(response, "评委分组更新成功");
        }

        /// <summary>
        /// 删除评委分组
        /// </summary>
        public async Task<ApiResponse<bool>> DeleteGroupAsync(int groupId, int userId)
        {
            var group = await _context.JudgeGroups
                .Include(g => g.Assignments)
                .FirstOrDefaultAsync(g => g.Id == groupId);

            if (group == null)
            {
                return ApiResponse<bool>.Fail("评委分组不存在", 404);
            }

            if (!await _authService.VerifyCompetitionOrganizerAsync(userId, group.CompetitionId))
            {
                return ApiResponse<bool>.Fail("没有权限删除评委分组", 403);
            }

            if (group.Assignments.Any())
            {
                return ApiResponse<bool>.Fail("该分组已有作品分配，无法删除", 400);
            }

            _context.JudgeGroups.Remove(group);
            await _context.SaveChangesAsync();

            return ApiResponse<bool>.Ok(true, "评委分组删除成功");
        }

        /// <summary>
        /// 添加评委到分组
        /// </summary>
        public async Task<ApiResponse<int>> AddJudgesToGroupAsync(
            int groupId, AddJudgesToGroupRequest request, int userId)
        {
            var group = await _context.JudgeGroups
                .Include(g => g.Members)
                .FirstOrDefaultAsync(g => g.Id == groupId);

            if (group == null)
            {
                return ApiResponse<int>.Fail("评委分组不存在", 404);
            }

            if (!await _authService.VerifyCompetitionOrganizerAsync(userId, group.CompetitionId))
            {
                return ApiResponse<int>.Fail("没有权限添加评委", 403);
            }

            var addedCount = 0;
            foreach (var judgeUserId in request.JudgeUserIds)
            {
                if (group.Members.Any(m => m.UserId == judgeUserId))
                {
                    continue;
                }

                var judge = await _context.Users
                    .Include(u => u.Role)
                    .FirstOrDefaultAsync(u => u.Id == judgeUserId);

                if (judge == null)
                {
                    continue;
                }

                if (judge.Role?.RoleCode != SystemRoles.Judge && 
                    judge.Role?.RoleCode != SystemRoles.Admin)
                {
                    continue;
                }

                var member = new JudgeGroupMember
                {
                    JudgeGroupId = groupId,
                    UserId = judgeUserId,
                    CreatedAt = DateTime.Now
                };

                _context.JudgeGroupMembers.Add(member);
                addedCount++;
            }

            await _context.SaveChangesAsync();

            return ApiResponse<int>.Ok(addedCount, $"成功添加{addedCount}名评委");
        }

        /// <summary>
        /// 从分组移除评委
        /// </summary>
        public async Task<ApiResponse<bool>> RemoveJudgeFromGroupAsync(
            int groupId, int judgeUserId, int userId)
        {
            var group = await _context.JudgeGroups
                .Include(g => g.Members)
                .FirstOrDefaultAsync(g => g.Id == groupId);

            if (group == null)
            {
                return ApiResponse<bool>.Fail("评委分组不存在", 404);
            }

            if (!await _authService.VerifyCompetitionOrganizerAsync(userId, group.CompetitionId))
            {
                return ApiResponse<bool>.Fail("没有权限移除评委", 403);
            }

            var member = group.Members.FirstOrDefault(m => m.UserId == judgeUserId);
            if (member == null)
            {
                return ApiResponse<bool>.Fail("该评委不在分组中", 404);
            }

            var hasAssignment = await _context.JudgeAssignments
                .AnyAsync(a => a.JudgeGroupId == groupId && a.JudgeId == judgeUserId);

            if (hasAssignment)
            {
                return ApiResponse<bool>.Fail("该评委已有作品分配，无法移除", 400);
            }

            _context.JudgeGroupMembers.Remove(member);
            await _context.SaveChangesAsync();

            return ApiResponse<bool>.Ok(true, "评委已从分组移除");
        }

        #endregion

        #region 分组查询

        /// <summary>
        /// 获取赛事的评委分组列表
        /// </summary>
        public async Task<ApiResponse<List<JudgeGroupResponse>>> GetGroupsByCompetitionAsync(
            int competitionId, int userId)
        {
            var isOrganizer = await _authService.VerifyCompetitionOrganizerAsync(userId, competitionId);
            var isAdmin = await _authService.VerifyRoleAsync(userId, SystemRoles.Admin);
            var isJudge = await _authService.VerifyCompetitionJudgeAsync(userId, competitionId);

            if (!isOrganizer && !isAdmin && !isJudge)
            {
                return ApiResponse<List<JudgeGroupResponse>>.Fail("没有权限查看", 403);
            }

            var groups = await _context.JudgeGroups
                .Include(g => g.Leader)
                .Include(g => g.Members)
                .Include(g => g.Assignments)
                .Where(g => g.CompetitionId == competitionId)
                .OrderBy(g => g.CreatedAt)
                .ToListAsync();

            var responses = groups.Select(g => g.ToJudgeGroupResponse()).ToList();
            return ApiResponse<List<JudgeGroupResponse>>.Ok(responses);
        }

        /// <summary>
        /// 获取评委分组详情
        /// </summary>
        public async Task<ApiResponse<JudgeGroupDetailResponse>> GetGroupByIdAsync(
            int groupId, int userId)
        {
            var group = await _context.JudgeGroups
                .Include(g => g.Competition)
                .Include(g => g.Leader)
                .Include(g => g.Members)
                    .ThenInclude(m => m.User)
                .Include(g => g.Assignments)
                    .ThenInclude(a => a.Work)
                .Include(g => g.Assignments)
                    .ThenInclude(a => a.Judge)
                .FirstOrDefaultAsync(g => g.Id == groupId);

            if (group == null)
            {
                return ApiResponse<JudgeGroupDetailResponse>.Fail("评委分组不存在", 404);
            }

            var isOrganizer = await _authService.VerifyCompetitionOrganizerAsync(userId, group.CompetitionId);
            var isAdmin = await _authService.VerifyRoleAsync(userId, SystemRoles.Admin);
            var isMember = group.Members.Any(m => m.UserId == userId);

            if (!isOrganizer && !isAdmin && !isMember)
            {
                return ApiResponse<JudgeGroupDetailResponse>.Fail("没有权限查看", 403);
            }

            var response = await GetGroupDetailResponseAsync(groupId);
            return ApiResponse<JudgeGroupDetailResponse>.Ok(response);
        }

        /// <summary>
        /// 获取我参与的分组列表
        /// </summary>
        public async Task<ApiResponse<List<JudgeGroupResponse>>> GetMyGroupsAsync(
            int judgeId, int? competitionId = null)
        {
            var queryable = _context.JudgeGroupMembers
                .Include(m => m.JudgeGroup)
                    .ThenInclude(g => g.Leader)
                .Include(m => m.JudgeGroup)
                    .ThenInclude(g => g.Members)
                .Include(m => m.JudgeGroup)
                    .ThenInclude(g => g.Assignments)
                .Where(m => m.UserId == judgeId)
                .AsQueryable();

            if (competitionId.HasValue)
            {
                queryable = queryable.Where(m => m.JudgeGroup!.CompetitionId == competitionId.Value);
            }

            var members = await queryable.ToListAsync();
            var groups = members.Select(m => m.JudgeGroup).Where(g => g != null).ToList();

            var responses = groups.Select(g => g!.ToJudgeGroupResponse()).ToList();
            return ApiResponse<List<JudgeGroupResponse>>.Ok(responses);
        }

        #endregion

        #region 作品分配

        /// <summary>
        /// 自动分配作品到评委
        /// </summary>
        public async Task<ApiResponse<int>> AutoAssignWorksAsync(
            int competitionId, AutoAssignWorksRequest request, int userId)
        {
            if (!await _authService.VerifyCompetitionOrganizerAsync(userId, competitionId))
            {
                return ApiResponse<int>.Fail("没有权限分配作品", 403);
            }

            var groups = await _context.JudgeGroups
                .Include(g => g.Members)
                .Where(g => g.CompetitionId == competitionId)
                .ToListAsync();

            if (!groups.Any() || !groups.SelectMany(g => g.Members).Any())
            {
                return ApiResponse<int>.Fail("没有可用的评委分组", 400);
            }

            var works = await _context.Works
                .Where(w => w.CompetitionId == competitionId &&
                    w.Status >= (int)WorkStatus.Submitted)
                .OrderBy(w => w.Id)
                .ToListAsync();

            if (!works.Any())
            {
                return ApiResponse<int>.Ok(0, "没有需要分配的作品");
            }

            var allJudges = groups
                .SelectMany(g => g.Members.Select(m => new { Group = g, JudgeId = m.UserId }))
                .ToList();

            if (!allJudges.Any())
            {
                return ApiResponse<int>.Ok(0, "没有可用的评委");
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var assignmentCount = 0;
                var random = new Random();

                for (var workIndex = 0; workIndex < works.Count; workIndex++)
                {
                    var work = works[workIndex];
                    var availableJudges = request.RandomAssignment 
                        ? allJudges.OrderBy(_ => random.Next()).ToList()
                        : allJudges;

                    var judgesToAssign = availableJudges
                        .Take(request.JudgesPerWork)
                        .ToList();

                    foreach (var judgeInfo in judgesToAssign)
                    {
                        var existing = await _context.JudgeAssignments
                            .FirstOrDefaultAsync(a => 
                                a.WorkId == work.Id && 
                                a.JudgeId == judgeInfo.JudgeId);

                        if (existing != null)
                        {
                            continue;
                        }

                        var assignment = new JudgeAssignment
                        {
                            JudgeGroupId = judgeInfo.Group.Id,
                            JudgeId = judgeInfo.JudgeId,
                            WorkId = work.Id,
                            IsScored = false,
                            CreatedAt = DateTime.Now
                        };

                        _context.JudgeAssignments.Add(assignment);
                        assignmentCount++;
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                _logger.LogInformation(
                    "用户 {UserId} 完成作品自动分配，共 {Count} 条分配记录", 
                    userId, assignmentCount);

                return ApiResponse<int>.Ok(assignmentCount, $"成功分配{assignmentCount}条评分任务");
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        /// <summary>
        /// 取消分配
        /// </summary>
        public async Task<ApiResponse<bool>> CancelAssignmentAsync(int assignmentId, int userId)
        {
            var assignment = await _context.JudgeAssignments
                .Include(a => a.JudgeGroup)
                .FirstOrDefaultAsync(a => a.Id == assignmentId);

            if (assignment == null)
            {
                return ApiResponse<bool>.Fail("分配记录不存在", 404);
            }

            if (assignment.JudgeGroup == null)
            {
                return ApiResponse<bool>.Fail("分组信息不存在", 404);
            }

            if (!await _authService.VerifyCompetitionOrganizerAsync(userId, assignment.JudgeGroup.CompetitionId))
            {
                return ApiResponse<bool>.Fail("没有权限取消分配", 403);
            }

            if (assignment.IsScored)
            {
                return ApiResponse<bool>.Fail("该分配已完成评分，无法取消", 400);
            }

            _context.JudgeAssignments.Remove(assignment);
            await _context.SaveChangesAsync();

            return ApiResponse<bool>.Ok(true, "分配已取消");
        }

        #endregion

        #region 评分操作

        /// <summary>
        /// 获取我的待评分作品列表
        /// </summary>
        public async Task<ApiResponse<List<JudgeAssignmentResponse>>> GetMyAssignmentsAsync(
            int judgeId, int? competitionId = null, bool onlyPending = true)
        {
            var queryable = _context.JudgeAssignments
                .Include(a => a.Work)
                .Include(a => a.Judge)
                .Include(a => a.JudgeGroup)
                .Where(a => a.JudgeId == judgeId)
                .AsQueryable();

            if (competitionId.HasValue)
            {
                queryable = queryable.Where(a => a.JudgeGroup!.CompetitionId == competitionId.Value);
            }

            if (onlyPending)
            {
                queryable = queryable.Where(a => !a.IsScored);
            }

            var assignments = await queryable
                .OrderBy(a => a.CreatedAt)
                .ToListAsync();

            var responses = assignments.Select(a => a.ToJudgeAssignmentResponse()).ToList();
            return ApiResponse<List<JudgeAssignmentResponse>>.Ok(responses);
        }

        /// <summary>
        /// 提交评分
        /// </summary>
        public async Task<ApiResponse<bool>> SubmitScoreAsync(
            SubmitScoreRequest request, int judgeId)
        {
            var assignment = await _context.JudgeAssignments
                .Include(a => a.Work)
                    .ThenInclude(w => w!.Competition)
                .FirstOrDefaultAsync(a => a.WorkId == request.WorkId && a.JudgeId == judgeId);

            if (assignment == null)
            {
                return ApiResponse<bool>.Fail("您没有被分配该作品的评分任务", 404);
            }

            if (assignment.IsScored)
            {
                return ApiResponse<bool>.Fail("您已完成该作品的评分", 400);
            }

            var competition = assignment.Work?.Competition;
            if (competition == null)
            {
                return ApiResponse<bool>.Fail("赛事信息不存在", 404);
            }

            var now = DateTime.Now;
            if (now < competition.ReviewStartTime || now > competition.ReviewEndTime)
            {
                return ApiResponse<bool>.Fail("不在评审时间范围内", 400);
            }

            var scoringCriteria = await _context.ScoringCriteria
                .Where(c => c.CompetitionId == competition.Id && c.IsEnabled)
                .OrderBy(c => c.SortOrder)
                .ToListAsync();

            if (!scoringCriteria.Any())
            {
                return ApiResponse<bool>.Fail("赛事未配置评分标准", 400);
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var rawTotalScore = 0m;
                var weightedTotalScore = 0m;

                var score = new Score
                {
                    WorkId = request.WorkId,
                    JudgeId = judgeId,
                    Comment = request.Comment,
                    CreatedAt = now,
                    UpdatedAt = now
                };

                _context.Scores.Add(score);
                await _context.SaveChangesAsync();

                foreach (var criterion in scoringCriteria)
                {
                    var subItem = request.SubItems
                        .FirstOrDefault(s => s.ScoringCriterionId == criterion.Id);

                    if (subItem == null)
                    {
                        await transaction.RollbackAsync();
                        return ApiResponse<bool>.Fail(
                            $"缺少评分项：{criterion.ItemName}", 400);
                    }

                    if (subItem.ScoreValue < 0 || subItem.ScoreValue > criterion.MaxScore)
                    {
                        await transaction.RollbackAsync();
                        return ApiResponse<bool>.Fail(
                            $"评分项 {criterion.ItemName} 的分数应在 0-{criterion.MaxScore} 之间", 400);
                    }

                    var weightedScore = subItem.ScoreValue * (criterion.Weight / 100);
                    rawTotalScore += subItem.ScoreValue;
                    weightedTotalScore += weightedScore;

                    var subItemScore = new SubItemScore
                    {
                        ScoreId = score.Id,
                        ScoringCriterionId = criterion.Id,
                        ScoreValue = subItem.ScoreValue,
                        WeightedScore = weightedScore,
                        Comment = subItem.Comment,
                        CreatedAt = now
                    };

                    _context.SubItemScores.Add(subItemScore);
                }

                score.RawTotalScore = Math.Round(rawTotalScore, 2);
                score.TotalScore = Math.Round(weightedTotalScore, 2);
                await _context.SaveChangesAsync();

                assignment.IsScored = true;
                assignment.ScoredAt = now;
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                _logger.LogInformation(
                    "评委 {JudgeId} 完成作品 {WorkId} 的评分，总分 {TotalScore}",
                    judgeId, request.WorkId, score.TotalScore);

                return ApiResponse<bool>.Ok(true, "评分提交成功");
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        /// <summary>
        /// 获取我对某个作品的评分详情
        /// </summary>
        public async Task<ApiResponse<ScoreDetailResponse>> GetMyScoreAsync(
            int workId, int judgeId)
        {
            var score = await _context.Scores
                .Include(s => s.Judge)
                .Include(s => s.SubItemScores)
                    .ThenInclude(si => si.ScoringCriterion)
                .FirstOrDefaultAsync(s => s.WorkId == workId && s.JudgeId == judgeId);

            if (score == null)
            {
                return ApiResponse<ScoreDetailResponse>.Ok(
                    new ScoreDetailResponse(), "暂无评分记录");
            }

            var response = new ScoreDetailResponse
            {
                Id = score.Id,
                WorkId = score.WorkId,
                JudgeId = score.JudgeId,
                JudgeName = score.Judge?.RealName ?? string.Empty,
                TotalScore = score.TotalScore,
                RawTotalScore = score.RawTotalScore,
                Comment = score.Comment,
                CreatedAt = score.CreatedAt,
                SubItems = score.SubItemScores.Select(si => new SubItemScoreDetailResponse
                {
                    ItemName = si.ScoringCriterion?.ItemName ?? string.Empty,
                    MaxScore = si.ScoringCriterion?.MaxScore ?? 0,
                    Weight = si.ScoringCriterion?.Weight ?? 0,
                    ScoreValue = si.ScoreValue,
                    WeightedScore = si.WeightedScore,
                    Comment = si.Comment
                }).ToList()
            };

            return ApiResponse<ScoreDetailResponse>.Ok(response);
        }

        #endregion

        #region 私有方法

        /// <summary>
        /// 获取评委分组详情响应
        /// </summary>
        private async Task<JudgeGroupDetailResponse> GetGroupDetailResponseAsync(int groupId)
        {
            var group = await _context.JudgeGroups
                .Include(g => g.Competition)
                .Include(g => g.Leader)
                .Include(g => g.Members)
                    .ThenInclude(m => m.User)
                .Include(g => g.Assignments)
                    .ThenInclude(a => a.Work)
                .Include(g => g.Assignments)
                    .ThenInclude(a => a.Judge)
                .FirstOrDefaultAsync(g => g.Id == groupId);

            if (group == null)
            {
                throw new InvalidOperationException("评委分组不存在");
            }

            return new JudgeGroupDetailResponse
            {
                Id = group.Id,
                CompetitionId = group.CompetitionId,
                GroupName = group.GroupName,
                Description = group.Description,
                Leader = group.Leader?.ToUserInfoResponse(),
                Members = group.Members
                    .Select(m => m.User?.ToUserInfoResponse())
                    .Where(u => u != null)
                    .ToList()!,
                Assignments = group.Assignments
                    .Select(a => a.ToJudgeAssignmentResponse())
                    .ToList(),
                CreatedAt = group.CreatedAt
            };
        }

        #endregion
    }
}
