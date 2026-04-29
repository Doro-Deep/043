using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CampusCompetitionSystem.Core.Entities
{
    /// <summary>
    /// 用户实体 - 系统中的所有用户，包括管理员、组织者、评委、学生
    /// </summary>
    public class User
    {
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// 用户名（登录用）
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string Username { get; set; } = string.Empty;

        /// <summary>
        /// 密码（加密存储）
        /// </summary>
        [Required]
        [MaxLength(256)]
        public string PasswordHash { get; set; } = string.Empty;

        /// <summary>
        /// 真实姓名
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string RealName { get; set; } = string.Empty;

        /// <summary>
        /// 邮箱
        /// </summary>
        [MaxLength(100)]
        public string? Email { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        [MaxLength(20)]
        public string? Phone { get; set; }

        /// <summary>
        /// 角色ID
        /// </summary>
        public int RoleId { get; set; }

        /// <summary>
        /// 导航属性 - 角色
        /// </summary>
        [ForeignKey(nameof(RoleId))]
        public virtual Role? Role { get; set; }

        /// <summary>
        /// 学号/工号（学生和老师使用）
        /// </summary>
        [MaxLength(20)]
        public string? StudentNo { get; set; }

        /// <summary>
        /// 学院/部门
        /// </summary>
        [MaxLength(100)]
        public string? Department { get; set; }

        /// <summary>
        /// 专业（学生使用）
        /// </summary>
        [MaxLength(100)]
        public string? Major { get; set; }

        /// <summary>
        /// 账户是否激活
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// 最后登录时间
        /// </summary>
        public DateTime? LastLoginAt { get; set; }

        /// <summary>
        /// 导航属性 - 作为组织者发布的赛事
        /// </summary>
        public virtual ICollection<Competition> OrganizedCompetitions { get; set; } = new List<Competition>();

        /// <summary>
        /// 导航属性 - 作为评委参与的分组
        /// </summary>
        public virtual ICollection<JudgeGroupMember> JudgeGroups { get; set; } = new List<JudgeGroupMember>();

        /// <summary>
        /// 导航属性 - 提交的报名申请
        /// </summary>
        public virtual ICollection<Registration> Registrations { get; set; } = new List<Registration>();

        /// <summary>
        /// 导航属性 - 给出的评分
        /// </summary>
        public virtual ICollection<Score> GivenScores { get; set; } = new List<Score>();
    }
}
