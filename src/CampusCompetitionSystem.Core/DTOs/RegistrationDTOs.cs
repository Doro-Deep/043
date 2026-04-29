using System.ComponentModel.DataAnnotations;

namespace CampusCompetitionSystem.Core.DTOs
{
    #region 报名请求

    /// <summary>
    /// 提交报名请求
    /// </summary>
    public class SubmitRegistrationRequest
    {
        /// <summary>
        /// 赛事ID
        /// </summary>
        [Required(ErrorMessage = "赛事ID不能为空")]
        public int CompetitionId { get; set; }

        /// <summary>
        /// 团队名称（团队报名时必填）
        /// </summary>
        [StringLength(100, ErrorMessage = "团队名称不能超过100个字符")]
        public string? TeamName { get; set; }

        /// <summary>
        /// 团队成员用户ID列表
        /// </summary>
        public List<int>? TeamMemberUserIds { get; set; }
    }

    /// <summary>
    /// 审核报名请求
    /// </summary>
    public class ReviewRegistrationRequest
    {
        /// <summary>
        /// 审核结果（1=通过，2=拒绝）
        /// </summary>
        [Required(ErrorMessage = "审核结果不能为空")]
        [Range(1, 2, ErrorMessage = "审核结果只能是1（通过）或2（拒绝）")]
        public int Status { get; set; }

        /// <summary>
        /// 审核意见
        /// </summary>
        [StringLength(500, ErrorMessage = "审核意见不能超过500个字符")]
        public string? ReviewComment { get; set; }
    }

    #endregion

    #region 报名响应

    /// <summary>
    /// 报名列表响应
    /// </summary>
    public class RegistrationListResponse
    {
        /// <summary>
        /// 报名记录ID
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// 赛事ID
        /// </summary>
        public int CompetitionId { get; set; }

        /// <summary>
        /// 赛事名称
        /// </summary>
        public string CompetitionTitle { get; set; } = string.Empty;

        /// <summary>
        /// 报名人ID
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// 报名人姓名
        /// </summary>
        public string UserName { get; set; } = string.Empty;

        /// <summary>
        /// 报名人学号/工号
        /// </summary>
        public string? UserStudentNo { get; set; }

        /// <summary>
        /// 报名人学院/部门
        /// </summary>
        public string? UserDepartment { get; set; }

        /// <summary>
        /// 团队名称
        /// </summary>
        public string? TeamName { get; set; }

        /// <summary>
        /// 是否为团队报名
        /// </summary>
        public bool IsTeam { get; set; }

        /// <summary>
        /// 团队成员数量
        /// </summary>
        public int TeamMemberCount { get; set; }

        /// <summary>
        /// 报名状态值
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 报名状态名称
        /// </summary>
        public string StatusName { get; set; } = string.Empty;

        /// <summary>
        /// 审核人ID
        /// </summary>
        public int? ReviewedById { get; set; }

        /// <summary>
        /// 审核人姓名
        /// </summary>
        public string? ReviewedByName { get; set; }

        /// <summary>
        /// 审核意见
        /// </summary>
        public string? ReviewComment { get; set; }

        /// <summary>
        /// 审核时间
        /// </summary>
        public DateTime? ReviewedAt { get; set; }

        /// <summary>
        /// 申请时间
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }

    /// <summary>
    /// 报名详情响应
    /// </summary>
    public class RegistrationDetailResponse
    {
        /// <summary>
        /// 报名记录ID
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// 赛事信息
        /// </summary>
        public CompetitionListResponse? Competition { get; set; }

        /// <summary>
        /// 报名人信息
        /// </summary>
        public UserInfoResponse? User { get; set; }

        /// <summary>
        /// 团队名称
        /// </summary>
        public string? TeamName { get; set; }

        /// <summary>
        /// 报名状态
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 报名状态名称
        /// </summary>
        public string StatusName { get; set; } = string.Empty;

        /// <summary>
        /// 审核人信息
        /// </summary>
        public UserInfoResponse? ReviewedBy { get; set; }

        /// <summary>
        /// 审核意见
        /// </summary>
        public string? ReviewComment { get; set; }

        /// <summary>
        /// 审核时间
        /// </summary>
        public DateTime? ReviewedAt { get; set; }

        /// <summary>
        /// 团队成员列表
        /// </summary>
        public List<TeamMemberResponse> TeamMembers { get; set; } = new List<TeamMemberResponse>();

        /// <summary>
        /// 提交的作品列表
        /// </summary>
        public List<WorkListResponse> Works { get; set; } = new List<WorkListResponse>();

        /// <summary>
        /// 申请时间
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }

    /// <summary>
    /// 团队成员响应
    /// </summary>
    public class TeamMemberResponse
    {
        /// <summary>
        /// ID
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        public string Username { get; set; } = string.Empty;

        /// <summary>
        /// 真实姓名
        /// </summary>
        public string RealName { get; set; } = string.Empty;

        /// <summary>
        /// 学号/工号
        /// </summary>
        public string? StudentNo { get; set; }

        /// <summary>
        /// 学院/部门
        /// </summary>
        public string? Department { get; set; }

        /// <summary>
        /// 在团队中的角色
        /// </summary>
        public string? RoleInTeam { get; set; }

        /// <summary>
        /// 是否为队长
        /// </summary>
        public bool IsLeader { get; set; }
    }

    #endregion
}
