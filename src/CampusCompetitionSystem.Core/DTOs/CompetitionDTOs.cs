using System.ComponentModel.DataAnnotations;

namespace CampusCompetitionSystem.Core.DTOs
{
    #region 赛事创建/更新

    /// <summary>
    /// 创建赛事请求
    /// </summary>
    public class CreateCompetitionRequest
    {
        /// <summary>
        /// 赛事名称
        /// </summary>
        [Required(ErrorMessage = "赛事名称不能为空")]
        [StringLength(200, ErrorMessage = "赛事名称不能超过200个字符")]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// 赛事简介
        /// </summary>
        [StringLength(1000, ErrorMessage = "赛事简介不能超过1000个字符")]
        public string? Description { get; set; }

        /// <summary>
        /// 赛事详细说明
        /// </summary>
        public string? DetailContent { get; set; }

        /// <summary>
        /// 赛事封面图片URL
        /// </summary>
        [StringLength(500, ErrorMessage = "封面图片URL不能超过500个字符")]
        public string? CoverImageUrl { get; set; }

        /// <summary>
        /// 赛事类型
        /// </summary>
        [StringLength(100, ErrorMessage = "赛事类型不能超过100个字符")]
        public string? Category { get; set; }

        /// <summary>
        /// 赛事级别
        /// </summary>
        [StringLength(50, ErrorMessage = "赛事级别不能超过50个字符")]
        public string? Level { get; set; }

        /// <summary>
        /// 报名开始时间
        /// </summary>
        [Required(ErrorMessage = "报名开始时间不能为空")]
        public DateTime RegistrationStartTime { get; set; }

        /// <summary>
        /// 报名截止时间
        /// </summary>
        [Required(ErrorMessage = "报名截止时间不能为空")]
        public DateTime RegistrationEndTime { get; set; }

        /// <summary>
        /// 作品提交开始时间
        /// </summary>
        [Required(ErrorMessage = "作品提交开始时间不能为空")]
        public DateTime SubmissionStartTime { get; set; }

        /// <summary>
        /// 作品提交截止时间
        /// </summary>
        [Required(ErrorMessage = "作品提交截止时间不能为空")]
        public DateTime SubmissionEndTime { get; set; }

        /// <summary>
        /// 评审开始时间
        /// </summary>
        [Required(ErrorMessage = "评审开始时间不能为空")]
        public DateTime ReviewStartTime { get; set; }

        /// <summary>
        /// 评审截止时间
        /// </summary>
        [Required(ErrorMessage = "评审截止时间不能为空")]
        public DateTime ReviewEndTime { get; set; }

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
    }

    /// <summary>
    /// 更新赛事请求
    /// </summary>
    public class UpdateCompetitionRequest
    {
        /// <summary>
        /// 赛事名称
        /// </summary>
        [StringLength(200, ErrorMessage = "赛事名称不能超过200个字符")]
        public string? Title { get; set; }

        /// <summary>
        /// 赛事简介
        /// </summary>
        [StringLength(1000, ErrorMessage = "赛事简介不能超过1000个字符")]
        public string? Description { get; set; }

        /// <summary>
        /// 赛事详细说明
        /// </summary>
        public string? DetailContent { get; set; }

        /// <summary>
        /// 赛事封面图片URL
        /// </summary>
        [StringLength(500, ErrorMessage = "封面图片URL不能超过500个字符")]
        public string? CoverImageUrl { get; set; }

        /// <summary>
        /// 赛事类型
        /// </summary>
        [StringLength(100, ErrorMessage = "赛事类型不能超过100个字符")]
        public string? Category { get; set; }

        /// <summary>
        /// 赛事级别
        /// </summary>
        [StringLength(50, ErrorMessage = "赛事级别不能超过50个字符")]
        public string? Level { get; set; }

        /// <summary>
        /// 报名开始时间
        /// </summary>
        public DateTime? RegistrationStartTime { get; set; }

        /// <summary>
        /// 报名截止时间
        /// </summary>
        public DateTime? RegistrationEndTime { get; set; }

        /// <summary>
        /// 作品提交开始时间
        /// </summary>
        public DateTime? SubmissionStartTime { get; set; }

        /// <summary>
        /// 作品提交截止时间
        /// </summary>
        public DateTime? SubmissionEndTime { get; set; }

        /// <summary>
        /// 评审开始时间
        /// </summary>
        public DateTime? ReviewStartTime { get; set; }

        /// <summary>
        /// 评审截止时间
        /// </summary>
        public DateTime? ReviewEndTime { get; set; }

        /// <summary>
        /// 最大参赛人数
        /// </summary>
        public int? MaxParticipants { get; set; }

        /// <summary>
        /// 每人最多提交作品数
        /// </summary>
        public int? MaxWorksPerUser { get; set; }

        /// <summary>
        /// 是否需要团队报名
        /// </summary>
        public bool? IsTeamCompetition { get; set; }

        /// <summary>
        /// 团队最大人数
        /// </summary>
        public int? MaxTeamSize { get; set; }
    }

    #endregion

    #region 赛事响应

    /// <summary>
    /// 赛事列表响应
    /// </summary>
    public class CompetitionListResponse
    {
        /// <summary>
        /// 赛事ID
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// 赛事名称
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// 赛事简介
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// 赛事封面图片URL
        /// </summary>
        public string? CoverImageUrl { get; set; }

        /// <summary>
        /// 赛事类型
        /// </summary>
        public string? Category { get; set; }

        /// <summary>
        /// 赛事级别
        /// </summary>
        public string? Level { get; set; }

        /// <summary>
        /// 赛事状态值
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 赛事状态名称
        /// </summary>
        public string StatusName { get; set; } = string.Empty;

        /// <summary>
        /// 组织者ID
        /// </summary>
        public int OrganizerId { get; set; }

        /// <summary>
        /// 组织者姓名
        /// </summary>
        public string OrganizerName { get; set; } = string.Empty;

        /// <summary>
        /// 报名开始时间
        /// </summary>
        public DateTime RegistrationStartTime { get; set; }

        /// <summary>
        /// 报名截止时间
        /// </summary>
        public DateTime RegistrationEndTime { get; set; }

        /// <summary>
        /// 作品提交截止时间
        /// </summary>
        public DateTime SubmissionEndTime { get; set; }

        /// <summary>
        /// 结果公布时间
        /// </summary>
        public DateTime? ResultPublishTime { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }

    /// <summary>
    /// 赛事详情响应
    /// </summary>
    public class CompetitionDetailResponse
    {
        /// <summary>
        /// 赛事ID
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// 赛事名称
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// 赛事简介
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// 赛事详细说明
        /// </summary>
        public string? DetailContent { get; set; }

        /// <summary>
        /// 赛事封面图片URL
        /// </summary>
        public string? CoverImageUrl { get; set; }

        /// <summary>
        /// 赛事类型
        /// </summary>
        public string? Category { get; set; }

        /// <summary>
        /// 赛事级别
        /// </summary>
        public string? Level { get; set; }

        /// <summary>
        /// 赛事状态
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 赛事状态名称
        /// </summary>
        public string StatusName { get; set; } = string.Empty;

        /// <summary>
        /// 组织者信息
        /// </summary>
        public UserInfoResponse? Organizer { get; set; }

        /// <summary>
        /// 时间节点
        /// </summary>
        public CompetitionTimeline Timeline { get; set; } = new CompetitionTimeline();

        /// <summary>
        /// 参赛设置
        /// </summary>
        public CompetitionSettings Settings { get; set; } = new CompetitionSettings();

        /// <summary>
        /// 统计数据
        /// </summary>
        public CompetitionStatistics Statistics { get; set; } = new CompetitionStatistics();

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdatedAt { get; set; }
    }

    /// <summary>
    /// 赛事时间节点
    /// </summary>
    public class CompetitionTimeline
    {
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
    }

    /// <summary>
    /// 赛事参赛设置
    /// </summary>
    public class CompetitionSettings
    {
        /// <summary>
        /// 最大参赛人数（0表示不限）
        /// </summary>
        public int MaxParticipants { get; set; }

        /// <summary>
        /// 每人最多提交作品数
        /// </summary>
        public int MaxWorksPerUser { get; set; }

        /// <summary>
        /// 是否需要团队报名
        /// </summary>
        public bool IsTeamCompetition { get; set; }

        /// <summary>
        /// 团队最大人数
        /// </summary>
        public int MaxTeamSize { get; set; }

        /// <summary>
        /// 是否启用盲审
        /// </summary>
        public bool EnableBlindReview { get; set; }

        /// <summary>
        /// 是否启用分项打分
        /// </summary>
        public bool EnableSubItemScoring { get; set; }
    }

    /// <summary>
    /// 赛事统计数据
    /// </summary>
    public class CompetitionStatistics
    {
        /// <summary>
        /// 报名人数
        /// </summary>
        public int RegistrationCount { get; set; }

        /// <summary>
        /// 已通过审核人数
        /// </summary>
        public int ApprovedCount { get; set; }

        /// <summary>
        /// 提交作品数
        /// </summary>
        public int WorkCount { get; set; }

        /// <summary>
        /// 评委分组数
        /// </summary>
        public int JudgeGroupCount { get; set; }

        /// <summary>
        /// 评委人数
        /// </summary>
        public int JudgeCount { get; set; }

        /// <summary>
        /// 已完成评分数
        /// </summary>
        public int ScoredCount { get; set; }
    }

    #endregion

    #region 评分标准

    /// <summary>
    /// 创建评分标准请求
    /// </summary>
    public class CreateScoringCriterionRequest
    {
        /// <summary>
        /// 赛事ID
        /// </summary>
        [Required(ErrorMessage = "赛事ID不能为空")]
        public int CompetitionId { get; set; }

        /// <summary>
        /// 评分项名称
        /// </summary>
        [Required(ErrorMessage = "评分项名称不能为空")]
        [StringLength(100, ErrorMessage = "评分项名称不能超过100个字符")]
        public string ItemName { get; set; } = string.Empty;

        /// <summary>
        /// 评分项描述
        /// </summary>
        [StringLength(500, ErrorMessage = "评分项描述不能超过500个字符")]
        public string? Description { get; set; }

        /// <summary>
        /// 权重（百分比）
        /// </summary>
        [Range(0, 100, ErrorMessage = "权重要在0-100之间")]
        public decimal Weight { get; set; }

        /// <summary>
        /// 满分
        /// </summary>
        [Range(0.01, 1000, ErrorMessage = "满分要大于0")]
        public decimal MaxScore { get; set; } = 100;

        /// <summary>
        /// 排序序号
        /// </summary>
        public int SortOrder { get; set; } = 0;
    }

    /// <summary>
    /// 评分标准响应
    /// </summary>
    public class ScoringCriterionResponse
    {
        /// <summary>
        /// ID
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// 赛事ID
        /// </summary>
        public int CompetitionId { get; set; }

        /// <summary>
        /// 评分项名称
        /// </summary>
        public string ItemName { get; set; } = string.Empty;

        /// <summary>
        /// 评分项描述
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// 权重
        /// </summary>
        public decimal Weight { get; set; }

        /// <summary>
        /// 满分
        /// </summary>
        public decimal MaxScore { get; set; }

        /// <summary>
        /// 排序序号
        /// </summary>
        public int SortOrder { get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        public bool IsEnabled { get; set; }
    }

    #endregion
}
