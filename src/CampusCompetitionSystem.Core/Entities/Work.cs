using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CampusCompetitionSystem.Core.Entities
{
    /// <summary>
    /// 作品实体 - 管理参赛作品
    /// </summary>
    public class Work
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
        /// 报名记录ID
        /// </summary>
        public int RegistrationId { get; set; }

        /// <summary>
        /// 导航属性 - 报名记录
        /// </summary>
        [ForeignKey(nameof(RegistrationId))]
        public virtual Registration? Registration { get; set; }

        /// <summary>
        /// 作品标题
        /// </summary>
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// 作品简介
        /// </summary>
        [MaxLength(1000)]
        public string? Description { get; set; }

        /// <summary>
        /// 作品详细说明
        /// </summary>
        public string? DetailContent { get; set; }

        /// <summary>
        /// 盲审编号（用于盲审时隐藏作者信息）
        /// 格式：赛事ID-序号，如 1-001, 1-002
        /// </summary>
        [MaxLength(20)]
        public string? BlindReviewCode { get; set; }

        /// <summary>
        /// 作品状态
        /// </summary>
        public int Status { get; set; } = (int)WorkStatus.Draft;

        /// <summary>
        /// 归档前的状态（用于取消归档时恢复）
        /// </summary>
        public int? StatusBeforeArchive { get; set; }

        /// <summary>
        /// 提交时间
        /// </summary>
        public DateTime? SubmittedAt { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// 导航属性 - 作品文件
        /// </summary>
        public virtual ICollection<WorkFile> WorkFiles { get; set; } = new List<WorkFile>();

        /// <summary>
        /// 导航属性 - 评分记录
        /// </summary>
        public virtual ICollection<Score> Scores { get; set; } = new List<Score>();

        /// <summary>
        /// 导航属性 - 最终评分结果
        /// </summary>
        public virtual WorkFinalScore? FinalScore { get; set; }

        /// <summary>
        /// 导航属性 - 获奖记录
        /// </summary>
        public virtual AwardRecord? AwardRecord { get; set; }
    }

    /// <summary>
    /// 作品状态枚举
    /// </summary>
    public enum WorkStatus
    {
        /// <summary>
        /// 草稿
        /// </summary>
        Draft = 0,

        /// <summary>
        /// 已提交
        /// </summary>
        Submitted = 1,

        /// <summary>
        /// 评审中
        /// </summary>
        Reviewing = 2,

        /// <summary>
        /// 已评审
        /// </summary>
        Reviewed = 3,

        /// <summary>
        /// 已归档
        /// </summary>
        Archived = 4
    }

    /// <summary>
    /// 作品文件实体
    /// </summary>
    public class WorkFile
    {
        [Key]
        public int Id { get; set; }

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
        /// 文件名
        /// </summary>
        [Required]
        [MaxLength(255)]
        public string FileName { get; set; } = string.Empty;

        /// <summary>
        /// 文件存储路径
        /// </summary>
        [Required]
        [MaxLength(500)]
        public string FilePath { get; set; } = string.Empty;

        /// <summary>
        /// 文件大小（字节）
        /// </summary>
        public long FileSize { get; set; }

        /// <summary>
        /// 文件类型
        /// </summary>
        [MaxLength(50)]
        public string? ContentType { get; set; }

        /// <summary>
        /// 文件描述
        /// </summary>
        [MaxLength(200)]
        public string? Description { get; set; }

        /// <summary>
        /// 上传时间
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
