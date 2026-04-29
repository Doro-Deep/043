using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CampusCompetitionSystem.Core.Entities
{
    /// <summary>
    /// 评分标准实体 - 定义赛事的评分项和权重
    /// </summary>
    public class ScoringCriterion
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
        /// 评分项名称
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string ItemName { get; set; } = string.Empty;

        /// <summary>
        /// 评分项描述
        /// </summary>
        [MaxLength(500)]
        public string? Description { get; set; }

        /// <summary>
        /// 权重（百分比，如 30 表示 30%）
        /// </summary>
        public decimal Weight { get; set; }

        /// <summary>
        /// 满分
        /// </summary>
        public decimal MaxScore { get; set; } = 100;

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
        /// 导航属性 - 分项评分记录
        /// </summary>
        public virtual ICollection<SubItemScore> SubItemScores { get; set; } = new List<SubItemScore>();
    }

    /// <summary>
    /// 评分记录主表 - 记录评委对作品的整体评分
    /// </summary>
    public class Score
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
        /// 评委ID
        /// </summary>
        public int JudgeId { get; set; }

        /// <summary>
        /// 导航属性 - 评委
        /// </summary>
        [ForeignKey(nameof(JudgeId))]
        public virtual User? Judge { get; set; }

        /// <summary>
        /// 总分（加权后的总分）
        /// </summary>
        public decimal TotalScore { get; set; }

        /// <summary>
        /// 原始总分（各分项原始分之和）
        /// </summary>
        public decimal RawTotalScore { get; set; }

        /// <summary>
        /// 评委评语
        /// </summary>
        [MaxLength(2000)]
        public string? Comment { get; set; }

        /// <summary>
        /// 评分时间
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// 最后修改时间
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// 导航属性 - 分项评分
        /// </summary>
        public virtual ICollection<SubItemScore> SubItemScores { get; set; } = new List<SubItemScore>();
    }

    /// <summary>
    /// 分项评分记录 - 记录每个评分项的具体分数
    /// </summary>
    public class SubItemScore
    {
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// 评分记录ID
        /// </summary>
        public int ScoreId { get; set; }

        /// <summary>
        /// 导航属性 - 评分记录
        /// </summary>
        [ForeignKey(nameof(ScoreId))]
        public virtual Score? Score { get; set; }

        /// <summary>
        /// 评分标准ID
        /// </summary>
        public int ScoringCriterionId { get; set; }

        /// <summary>
        /// 导航属性 - 评分标准
        /// </summary>
        [ForeignKey(nameof(ScoringCriterionId))]
        public virtual ScoringCriterion? ScoringCriterion { get; set; }

        /// <summary>
        /// 得分
        /// </summary>
        public decimal ScoreValue { get; set; }

        /// <summary>
        /// 加权后得分（ScoreValue * Weight）
        /// </summary>
        public decimal WeightedScore { get; set; }

        /// <summary>
        /// 分项评语
        /// </summary>
        [MaxLength(500)]
        public string? Comment { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    /// <summary>
    /// 作品最终评分 - 综合所有评委的评分结果
    /// </summary>
    public class WorkFinalScore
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
        /// 平均分
        /// </summary>
        public decimal AverageScore { get; set; }

        /// <summary>
        /// 去掉最高分和最低分后的平均分
        /// </summary>
        public decimal TrimmedAverageScore { get; set; }

        /// <summary>
        /// 加权平均分
        /// </summary>
        public decimal WeightedAverageScore { get; set; }

        /// <summary>
        /// 评委数量
        /// </summary>
        public int JudgeCount { get; set; }

        /// <summary>
        /// 最高分
        /// </summary>
        public decimal MaxScore { get; set; }

        /// <summary>
        /// 最低分
        /// </summary>
        public decimal MinScore { get; set; }

        /// <summary>
        /// 标准差
        /// </summary>
        public decimal StandardDeviation { get; set; }

        /// <summary>
        /// 排名
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// 统计时间
        /// </summary>
        public DateTime CalculatedAt { get; set; } = DateTime.Now;
    }
}
