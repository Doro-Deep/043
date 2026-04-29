using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CampusCompetitionSystem.Core.Entities
{
    /// <summary>
    /// 奖项设置实体 - 定义赛事的奖项等级和名额
    /// </summary>
    public class AwardSetting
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
        /// 奖项等级名称（如：一等奖、二等奖、三等奖、优秀奖）
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string AwardName { get; set; } = string.Empty;

        /// <summary>
        /// 奖项等级代码（用于排序，数字越小等级越高）
        /// </summary>
        public int AwardLevel { get; set; }

        /// <summary>
        /// 名额数量（0表示不限）
        /// </summary>
        public int Quota { get; set; }

        /// <summary>
        /// 最低分数要求
        /// </summary>
        public decimal MinimumScore { get; set; } = 0;

        /// <summary>
        /// 排序序号
        /// </summary>
        public int SortOrder { get; set; } = 0;

        /// <summary>
        /// 是否启用
        /// </summary>
        public bool IsEnabled { get; set; } = true;

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// 导航属性 - 获奖记录
        /// </summary>
        public virtual ICollection<AwardRecord> AwardRecords { get; set; } = new List<AwardRecord>();
    }

    /// <summary>
    /// 获奖记录实体 - 记录作品获得的奖项
    /// </summary>
    public class AwardRecord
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
        /// 作品ID
        /// </summary>
        public int WorkId { get; set; }

        /// <summary>
        /// 导航属性 - 作品
        /// </summary>
        [ForeignKey(nameof(WorkId))]
        public virtual Work? Work { get; set; }

        /// <summary>
        /// 奖项设置ID
        /// </summary>
        public int AwardSettingId { get; set; }

        /// <summary>
        /// 导航属性 - 奖项设置
        /// </summary>
        [ForeignKey(nameof(AwardSettingId))]
        public virtual AwardSetting? AwardSetting { get; set; }

        /// <summary>
        /// 最终排名
        /// </summary>
        public int FinalRank { get; set; }

        /// <summary>
        /// 最终得分
        /// </summary>
        public decimal FinalScore { get; set; }

        /// <summary>
        /// 是否公示
        /// </summary>
        public bool IsPublished { get; set; } = false;

        /// <summary>
        /// 公示时间
        /// </summary>
        public DateTime? PublishedAt { get; set; }

        /// <summary>
        /// 获奖证书编号
        /// </summary>
        [MaxLength(50)]
        public string? CertificateNumber { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
