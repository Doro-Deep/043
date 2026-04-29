using System.ComponentModel.DataAnnotations;

namespace CampusCompetitionSystem.Core.DTOs
{
    #region 作品请求

    /// <summary>
    /// 创建/更新作品请求
    /// </summary>
    public class SaveWorkRequest
    {
        /// <summary>
        /// 报名记录ID
        /// </summary>
        [Required(ErrorMessage = "报名记录ID不能为空")]
        public int RegistrationId { get; set; }

        /// <summary>
        /// 作品标题
        /// </summary>
        [Required(ErrorMessage = "作品标题不能为空")]
        [StringLength(200, ErrorMessage = "作品标题不能超过200个字符")]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// 作品简介
        /// </summary>
        [StringLength(1000, ErrorMessage = "作品简介不能超过1000个字符")]
        public string? Description { get; set; }

        /// <summary>
        /// 作品详细说明
        /// </summary>
        public string? DetailContent { get; set; }
    }

    /// <summary>
    /// 提交作品请求
    /// </summary>
    public class SubmitWorkRequest
    {
        /// <summary>
        /// 作品ID
        /// </summary>
        [Required(ErrorMessage = "作品ID不能为空")]
        public int WorkId { get; set; }
    }

    #endregion

    #region 作品响应

    /// <summary>
    /// 作品列表响应
    /// </summary>
    public class WorkListResponse
    {
        /// <summary>
        /// 作品ID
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
        /// 报名记录ID
        /// </summary>
        public int RegistrationId { get; set; }

        /// <summary>
        /// 作品标题
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// 作品简介
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// 盲审编号
        /// </summary>
        public string? BlindReviewCode { get; set; }

        /// <summary>
        /// 作品状态值
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 作品状态名称
        /// </summary>
        public string StatusName { get; set; } = string.Empty;

        /// <summary>
        /// 作者/团队名称
        /// </summary>
        public string AuthorName { get; set; } = string.Empty;

        /// <summary>
        /// 文件数量
        /// </summary>
        public int FileCount { get; set; }

        /// <summary>
        /// 提交时间
        /// </summary>
        public DateTime? SubmittedAt { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }

    /// <summary>
    /// 作品详情响应（用于作者查看）
    /// </summary>
    public class WorkDetailResponse
    {
        /// <summary>
        /// 作品ID
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// 赛事ID
        /// </summary>
        public int CompetitionId { get; set; }

        /// <summary>
        /// 赛事信息
        /// </summary>
        public CompetitionListResponse? Competition { get; set; }

        /// <summary>
        /// 报名记录ID
        /// </summary>
        public int RegistrationId { get; set; }

        /// <summary>
        /// 报名信息
        /// </summary>
        public RegistrationListResponse? Registration { get; set; }

        /// <summary>
        /// 作品标题
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// 作品简介
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// 作品详细说明
        /// </summary>
        public string? DetailContent { get; set; }

        /// <summary>
        /// 盲审编号
        /// </summary>
        public string? BlindReviewCode { get; set; }

        /// <summary>
        /// 作品状态
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 作品状态名称
        /// </summary>
        public string StatusName { get; set; } = string.Empty;

        /// <summary>
        /// 文件列表
        /// </summary>
        public List<WorkFileResponse> Files { get; set; } = new List<WorkFileResponse>();

        /// <summary>
        /// 评分结果（如果已评审）
        /// </summary>
        public WorkScoreResult? ScoreResult { get; set; }

        /// <summary>
        /// 获奖信息（如果获奖）
        /// </summary>
        public WorkAwardResult? AwardResult { get; set; }

        /// <summary>
        /// 提交时间
        /// </summary>
        public DateTime? SubmittedAt { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        public DateTime UpdatedAt { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }

    /// <summary>
    /// 盲审作品详情响应（隐藏作者信息）
    /// </summary>
    public class BlindWorkDetailResponse
    {
        /// <summary>
        /// 作品ID
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// 盲审编号
        /// </summary>
        public string BlindReviewCode { get; set; } = string.Empty;

        /// <summary>
        /// 作品标题
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// 作品简介
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// 作品详细说明
        /// </summary>
        public string? DetailContent { get; set; }

        /// <summary>
        /// 文件列表
        /// </summary>
        public List<WorkFileResponse> Files { get; set; } = new List<WorkFileResponse>();
    }

    /// <summary>
    /// 作品文件响应
    /// </summary>
    public class WorkFileResponse
    {
        /// <summary>
        /// 文件ID
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// 文件名
        /// </summary>
        public string FileName { get; set; } = string.Empty;

        /// <summary>
        /// 文件大小（字节）
        /// </summary>
        public long FileSize { get; set; }

        /// <summary>
        /// 文件类型
        /// </summary>
        public string? ContentType { get; set; }

        /// <summary>
        /// 文件描述
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// 上传时间
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }

    /// <summary>
    /// 作品评分结果
    /// </summary>
    public class WorkScoreResult
    {
        /// <summary>
        /// 平均分
        /// </summary>
        public decimal AverageScore { get; set; }

        /// <summary>
        /// 去掉最高分最低分后的平均分
        /// </summary>
        public decimal TrimmedAverageScore { get; set; }

        /// <summary>
        /// 排名
        /// </summary>
        public int Rank { get; set; }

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
    }

    /// <summary>
    /// 作品获奖结果
    /// </summary>
    public class WorkAwardResult
    {
        /// <summary>
        /// 奖项名称
        /// </summary>
        public string AwardName { get; set; } = string.Empty;

        /// <summary>
        /// 奖项等级
        /// </summary>
        public int AwardLevel { get; set; }

        /// <summary>
        /// 最终排名
        /// </summary>
        public int FinalRank { get; set; }

        /// <summary>
        /// 最终得分
        /// </summary>
        public decimal FinalScore { get; set; }

        /// <summary>
        /// 证书编号
        /// </summary>
        public string? CertificateNumber { get; set; }

        /// <summary>
        /// 是否公示
        /// </summary>
        public bool IsPublished { get; set; }
    }

    #endregion

    #region 评分相关

    /// <summary>
    /// 提交评分请求
    /// </summary>
    public class SubmitScoreRequest
    {
        /// <summary>
        /// 作品ID
        /// </summary>
        [Required(ErrorMessage = "作品ID不能为空")]
        public int WorkId { get; set; }

        /// <summary>
        /// 分项评分列表
        /// </summary>
        [Required(ErrorMessage = "评分项不能为空")]
        public List<SubItemScoreRequest> SubItems { get; set; } = new List<SubItemScoreRequest>();

        /// <summary>
        /// 评委评语
        /// </summary>
        [StringLength(2000, ErrorMessage = "评语不能超过2000个字符")]
        public string? Comment { get; set; }
    }

    /// <summary>
    /// 分项评分请求
    /// </summary>
    public class SubItemScoreRequest
    {
        /// <summary>
        /// 评分标准ID
        /// </summary>
        [Required(ErrorMessage = "评分标准ID不能为空")]
        public int ScoringCriterionId { get; set; }

        /// <summary>
        /// 得分
        /// </summary>
        [Required(ErrorMessage = "得分不能为空")]
        [Range(0, 1000, ErrorMessage = "得分要在0-1000之间")]
        public decimal ScoreValue { get; set; }

        /// <summary>
        /// 分项评语
        /// </summary>
        [StringLength(500, ErrorMessage = "评语不能超过500个字符")]
        public string? Comment { get; set; }
    }

    /// <summary>
    /// 评分详情响应
    /// </summary>
    public class ScoreDetailResponse
    {
        /// <summary>
        /// 评分记录ID
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// 作品ID
        /// </summary>
        public int WorkId { get; set; }

        /// <summary>
        /// 评委ID
        /// </summary>
        public int JudgeId { get; set; }

        /// <summary>
        /// 评委姓名
        /// </summary>
        public string JudgeName { get; set; } = string.Empty;

        /// <summary>
        /// 总分（加权后）
        /// </summary>
        public decimal TotalScore { get; set; }

        /// <summary>
        /// 原始总分
        /// </summary>
        public decimal RawTotalScore { get; set; }

        /// <summary>
        /// 评委评语
        /// </summary>
        public string? Comment { get; set; }

        /// <summary>
        /// 分项评分详情
        /// </summary>
        public List<SubItemScoreDetailResponse> SubItems { get; set; } = new List<SubItemScoreDetailResponse>();

        /// <summary>
        /// 评分时间
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }

    /// <summary>
    /// 分项评分详情响应
    /// </summary>
    public class SubItemScoreDetailResponse
    {
        /// <summary>
        /// 评分项名称
        /// </summary>
        public string ItemName { get; set; } = string.Empty;

        /// <summary>
        /// 满分
        /// </summary>
        public decimal MaxScore { get; set; }

        /// <summary>
        /// 权重
        /// </summary>
        public decimal Weight { get; set; }

        /// <summary>
        /// 得分
        /// </summary>
        public decimal ScoreValue { get; set; }

        /// <summary>
        /// 加权后得分
        /// </summary>
        public decimal WeightedScore { get; set; }

        /// <summary>
        /// 分项评语
        /// </summary>
        public string? Comment { get; set; }
    }

    #endregion
}
