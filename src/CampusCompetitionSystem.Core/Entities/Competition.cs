using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CampusCompetitionSystem.Core.Entities
{
    /// <summary>
    /// 赛事实体 - 管理所有赛事信息
    /// </summary>
    public class Competition
    {
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// 赛事名称
        /// </summary>
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// 赛事简介
        /// </summary>
        [MaxLength(1000)]
        public string? Description { get; set; }

        /// <summary>
        /// 赛事详细说明
        /// </summary>
        public string? DetailContent { get; set; }

        /// <summary>
        /// 赛事封面图片URL
        /// </summary>
        [MaxLength(500)]
        public string? CoverImageUrl { get; set; }

        /// <summary>
        /// 赛事类型（如：程序设计、艺术设计、创业计划等）
        /// </summary>
        [MaxLength(100)]
        public string? Category { get; set; }

        /// <summary>
        /// 赛事级别（校级、市级、省级、国家级）
        /// </summary>
        [MaxLength(50)]
        public string? Level { get; set; }

        /// <summary>
        /// 组织者ID
        /// </summary>
        public int OrganizerId { get; set; }

        /// <summary>
        /// 导航属性 - 组织者
        /// </summary>
        [ForeignKey(nameof(OrganizerId))]
        public virtual User? Organizer { get; set; }

        /// <summary>
        /// 报名开始时间
        /// </summary>
        public DateTime RegistrationStartTime { get; set; }

        /// <summary>
        /// 报名截止时间
        /// </summary>
        public DateTime RegistrationEndTime { get; set; }

        /// <summary>
        /// 作品提交开始时间
        /// </summary>
        public DateTime SubmissionStartTime { get; set; }

        /// <summary>
        /// 作品提交截止时间
        /// </summary>
        public DateTime SubmissionEndTime { get; set; }

        /// <summary>
        /// 评审开始时间
        /// </summary>
        public DateTime ReviewStartTime { get; set; }

        /// <summary>
        /// 评审截止时间
        /// </summary>
        public DateTime ReviewEndTime { get; set; }

        /// <summary>
        /// 结果公布时间
        /// </summary>
        public DateTime? ResultPublishTime { get; set; }

        /// <summary>
        /// 赛事状态
        /// </summary>
        public int Status { get; set; } = (int)CompetitionStatus.Draft;

        /// <summary>
        /// 最大参赛人数（0表示不限）
        /// </summary>
        public int MaxParticipants { get; set; } = 0;

        /// <summary>
        /// 每人最多提交作品数
        /// </summary>
        public int MaxWorksPerUser { get; set; } = 1;

        /// <summary>
        /// 是否需要团队报名
        /// </summary>
        public bool IsTeamCompetition { get; set; } = false;

        /// <summary>
        /// 团队最大人数
        /// </summary>
        public int MaxTeamSize { get; set; } = 5;

        /// <summary>
        /// 是否启用盲审
        /// </summary>
        public bool EnableBlindReview { get; set; } = true;

        /// <summary>
        /// 是否启用分项打分
        /// </summary>
        public bool EnableSubItemScoring { get; set; } = true;

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// 导航属性 - 评分标准
        /// </summary>
        public virtual ICollection<ScoringCriterion> ScoringCriteria { get; set; } = new List<ScoringCriterion>();

        /// <summary>
        /// 导航属性 - 评委分组
        /// </summary>
        public virtual ICollection<JudgeGroup> JudgeGroups { get; set; } = new List<JudgeGroup>();

        /// <summary>
        /// 导航属性 - 报名记录
        /// </summary>
        public virtual ICollection<Registration> Registrations { get; set; } = new List<Registration>();

        /// <summary>
        /// 导航属性 - 作品
        /// </summary>
        public virtual ICollection<Work> Works { get; set; } = new List<Work>();

        /// <summary>
        /// 导航属性 - 奖项设置
        /// </summary>
        public virtual ICollection<AwardSetting> AwardSettings { get; set; } = new List<AwardSetting>();

        /// <summary>
        /// 导航属性 - 获奖记录
        /// </summary>
        public virtual ICollection<AwardRecord> AwardRecords { get; set; } = new List<AwardRecord>();
    }

    /// <summary>
    /// 赛事状态枚举
    /// </summary>
    public enum CompetitionStatus
    {
        /// <summary>
        /// 草稿 - 未发布
        /// </summary>
        Draft = 0,

        /// <summary>
        /// 报名中 - 已发布，正在接受报名
        /// </summary>
        Registration = 1,

        /// <summary>
        /// 作品提交中
        /// </summary>
        Submission = 2,

        /// <summary>
        /// 评审中
        /// </summary>
        Reviewing = 3,

        /// <summary>
        /// 已结束 - 结果已公布
        /// </summary>
        Completed = 4,

        /// <summary>
        /// 已取消
        /// </summary>
        Cancelled = 5
    }
}
