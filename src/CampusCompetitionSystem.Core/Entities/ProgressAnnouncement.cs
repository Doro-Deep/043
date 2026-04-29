using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CampusCompetitionSystem.Core.Entities
{
    /// <summary>
    /// 进度公示实体 - 发布赛事进度公告
    /// </summary>
    public class ProgressAnnouncement
    {
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// 赛事ID（可为空，表示系统公告）
        /// </summary>
        public int? CompetitionId { get; set; }

        /// <summary>
        /// 导航属性 - 赛事
        /// </summary>
        [ForeignKey(nameof(CompetitionId))]
        public virtual Competition? Competition { get; set; }

        /// <summary>
        /// 公告标题
        /// </summary>
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// 公告内容
        /// </summary>
        [Required]
        public string Content { get; set; } = string.Empty;

        /// <summary>
        /// 公告类型
        /// </summary>
        public int Type { get; set; } = (int)AnnouncementType.General;

        /// <summary>
        /// 是否置顶
        /// </summary>
        public bool IsTop { get; set; } = false;

        /// <summary>
        /// 是否发布
        /// </summary>
        public bool IsPublished { get; set; } = false;

        /// <summary>
        /// 发布时间
        /// </summary>
        public DateTime? PublishedAt { get; set; }

        /// <summary>
        /// 发布人ID
        /// </summary>
        public int? PublisherId { get; set; }

        /// <summary>
        /// 导航属性 - 发布人
        /// </summary>
        [ForeignKey(nameof(PublisherId))]
        public virtual User? Publisher { get; set; }

        /// <summary>
        /// 排序序号
        /// </summary>
        public int SortOrder { get; set; } = 0;

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }

    /// <summary>
    /// 公告类型枚举
    /// </summary>
    public enum AnnouncementType
    {
        /// <summary>
        /// 一般公告
        /// </summary>
        General = 0,

        /// <summary>
        /// 报名通知
        /// </summary>
        Registration = 1,

        /// <summary>
        /// 评审进度
        /// </summary>
        ReviewProgress = 2,

        /// <summary>
        /// 结果公示
        /// </summary>
        ResultPublication = 3,

        /// <summary>
        /// 重要通知
        /// </summary>
        Important = 4
    }
}
