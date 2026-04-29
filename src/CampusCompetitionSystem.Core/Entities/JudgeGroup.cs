using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CampusCompetitionSystem.Core.Entities
{
    /// <summary>
    /// 评委分组实体 - 管理评委分组
    /// </summary>
    public class JudgeGroup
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
        /// 分组名称
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string GroupName { get; set; } = string.Empty;

        /// <summary>
        /// 分组描述
        /// </summary>
        [MaxLength(500)]
        public string? Description { get; set; }

        /// <summary>
        /// 组长ID
        /// </summary>
        public int? LeaderId { get; set; }

        /// <summary>
        /// 导航属性 - 组长
        /// </summary>
        [ForeignKey(nameof(LeaderId))]
        public virtual User? Leader { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// 导航属性 - 评委成员
        /// </summary>
        public virtual ICollection<JudgeGroupMember> Members { get; set; } = new List<JudgeGroupMember>();

        /// <summary>
        /// 导航属性 - 分配的作品
        /// </summary>
        public virtual ICollection<JudgeAssignment> Assignments { get; set; } = new List<JudgeAssignment>();
    }

    /// <summary>
    /// 评委分组成员实体
    /// </summary>
    public class JudgeGroupMember
    {
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// 分组ID
        /// </summary>
        public int JudgeGroupId { get; set; }

        /// <summary>
        /// 导航属性 - 分组
        /// </summary>
        [ForeignKey(nameof(JudgeGroupId))]
        public virtual JudgeGroup? JudgeGroup { get; set; }

        /// <summary>
        /// 评委用户ID
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// 导航属性 - 评委用户
        /// </summary>
        [ForeignKey(nameof(UserId))]
        public virtual User? User { get; set; }

        /// <summary>
        /// 加入时间
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    /// <summary>
    /// 评委分配实体 - 记录哪些作品分配给哪些评委
    /// </summary>
    public class JudgeAssignment
    {
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// 分组ID
        /// </summary>
        public int JudgeGroupId { get; set; }

        /// <summary>
        /// 导航属性 - 分组
        /// </summary>
        [ForeignKey(nameof(JudgeGroupId))]
        public virtual JudgeGroup? JudgeGroup { get; set; }

        /// <summary>
        /// 评委用户ID
        /// </summary>
        public int JudgeId { get; set; }

        /// <summary>
        /// 导航属性 - 评委
        /// </summary>
        [ForeignKey(nameof(JudgeId))]
        public virtual User? Judge { get; set; }

        /// <summary>
        /// 作品ID
        /// </summary>
        public int WorkId { get; set; }

        /// <summary>
        /// 导航属性 - 作品
        /// </summary>
        [ForeignKey(nameof(WorkId))]
        public virtual Work? Work { get; set; }

        /// <summary>
        /// 是否已评分
        /// </summary>
        public bool IsScored { get; set; } = false;

        /// <summary>
        /// 评分时间
        /// </summary>
        public DateTime? ScoredAt { get; set; }

        /// <summary>
        /// 分配时间
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
