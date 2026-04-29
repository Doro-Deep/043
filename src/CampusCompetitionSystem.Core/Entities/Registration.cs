using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CampusCompetitionSystem.Core.Entities
{
    /// <summary>
    /// 报名实体 - 管理学生的报名申请
    /// </summary>
    public class Registration
    {
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// 赛事ID
        /// </summary>
        public int CompetitionId { get; set; }

        /// <summary>
        /// 导航属性 - 赛事
        /// </summary>
        [ForeignKey(nameof(CompetitionId))]
        public virtual Competition? Competition { get; set; }

        /// <summary>
        /// 报名人ID（队长/个人）
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// 导航属性 - 报名人
        /// </summary>
        [ForeignKey(nameof(UserId))]
        public virtual User? User { get; set; }

        /// <summary>
        /// 团队名称（团队报名时使用）
        /// </summary>
        [MaxLength(100)]
        public string? TeamName { get; set; }

        /// <summary>
        /// 报名状态
        /// </summary>
        public int Status { get; set; } = (int)RegistrationStatus.Pending;

        /// <summary>
        /// 审核人ID
        /// </summary>
        public int? ReviewedById { get; set; }

        /// <summary>
        /// 导航属性 - 审核人
        /// </summary>
        [ForeignKey(nameof(ReviewedById))]
        public virtual User? ReviewedBy { get; set; }

        /// <summary>
        /// 审核意见
        /// </summary>
        [MaxLength(500)]
        public string? ReviewComment { get; set; }

        /// <summary>
        /// 审核时间
        /// </summary>
        public DateTime? ReviewedAt { get; set; }

        /// <summary>
        /// 申请时间
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// 导航属性 - 团队成员
        /// </summary>
        public virtual ICollection<TeamMember> TeamMembers { get; set; } = new List<TeamMember>();

        /// <summary>
        /// 导航属性 - 提交的作品
        /// </summary>
        public virtual ICollection<Work> Works { get; set; } = new List<Work>();
    }

    /// <summary>
    /// 报名状态枚举
    /// </summary>
    public enum RegistrationStatus
    {
        /// <summary>
        /// 待审核
        /// </summary>
        Pending = 0,

        /// <summary>
        /// 已通过
        /// </summary>
        Approved = 1,

        /// <summary>
        /// 已拒绝
        /// </summary>
        Rejected = 2,

        /// <summary>
        /// 已取消
        /// </summary>
        Cancelled = 3
    }

    /// <summary>
    /// 团队成员实体
    /// </summary>
    public class TeamMember
    {
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// 报名记录ID
        /// </summary>
        public int RegistrationId { get; set; }

        /// <summary>
        /// 导航属性 - 报名记录
        /// </summary>
        [ForeignKey(nameof(RegistrationId))]
        public virtual Registration? Registration { get; set; }

        /// <summary>
        /// 成员用户ID
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// 导航属性 - 成员用户
        /// </summary>
        [ForeignKey(nameof(UserId))]
        public virtual User? User { get; set; }

        /// <summary>
        /// 成员在团队中的角色
        /// </summary>
        [MaxLength(50)]
        public string? RoleInTeam { get; set; }

        /// <summary>
        /// 是否为队长
        /// </summary>
        public bool IsLeader { get; set; } = false;

        /// <summary>
        /// 添加时间
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
