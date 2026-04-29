using System.ComponentModel.DataAnnotations;

namespace CampusCompetitionSystem.Core.DTOs
{
    #region 公告请求

    /// <summary>
    /// 创建公告请求
    /// </summary>
    public class CreateAnnouncementRequest
    {
        /// <summary>
        /// 赛事ID（可选，为空表示系统公告）
        /// </summary>
        public int? CompetitionId { get; set; }

        /// <summary>
        /// 公告标题
        /// </summary>
        [Required(ErrorMessage = "公告标题不能为空")]
        [StringLength(200, ErrorMessage = "公告标题不能超过200个字符")]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// 公告内容
        /// </summary>
        [Required(ErrorMessage = "公告内容不能为空")]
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
        /// 是否立即发布
        /// </summary>
        public bool PublishNow { get; set; } = true;
    }

    /// <summary>
    /// 更新公告请求
    /// </summary>
    public class UpdateAnnouncementRequest
    {
        /// <summary>
        /// 公告标题
        /// </summary>
        [StringLength(200, ErrorMessage = "公告标题不能超过200个字符")]
        public string? Title { get; set; }

        /// <summary>
        /// 公告内容
        /// </summary>
        public string? Content { get; set; }

        /// <summary>
        /// 公告类型
        /// </summary>
        public int? Type { get; set; }

        /// <summary>
        /// 是否置顶
        /// </summary>
        public bool? IsTop { get; set; }
    }

    #endregion

    #region 公告响应

    /// <summary>
    /// 公告列表响应
    /// </summary>
    public class AnnouncementListResponse
    {
        /// <summary>
        /// 公告ID
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// 赛事ID
        /// </summary>
        public int? CompetitionId { get; set; }

        /// <summary>
        /// 赛事名称
        /// </summary>
        public string? CompetitionTitle { get; set; }

        /// <summary>
        /// 公告标题
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// 公告内容摘要（前100字符）
        /// </summary>
        public string? Summary { get; set; }

        /// <summary>
        /// 公告类型值
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 公告类型名称
        /// </summary>
        public string TypeName { get; set; } = string.Empty;

        /// <summary>
        /// 是否置顶
        /// </summary>
        public bool IsTop { get; set; }

        /// <summary>
        /// 是否发布
        /// </summary>
        public bool IsPublished { get; set; }

        /// <summary>
        /// 发布时间
        /// </summary>
        public DateTime? PublishedAt { get; set; }

        /// <summary>
        /// 发布人ID
        /// </summary>
        public int? PublisherId { get; set; }

        /// <summary>
        /// 发布人姓名
        /// </summary>
        public string? PublisherName { get; set; }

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
    /// 公告详情响应
    /// </summary>
    public class AnnouncementDetailResponse
    {
        /// <summary>
        /// 公告ID
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// 赛事ID
        /// </summary>
        public int? CompetitionId { get; set; }

        /// <summary>
        /// 赛事信息
        /// </summary>
        public CompetitionListResponse? Competition { get; set; }

        /// <summary>
        /// 公告标题
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// 公告内容
        /// </summary>
        public string Content { get; set; } = string.Empty;

        /// <summary>
        /// 公告类型值
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 公告类型名称
        /// </summary>
        public string TypeName { get; set; } = string.Empty;

        /// <summary>
        /// 是否置顶
        /// </summary>
        public bool IsTop { get; set; }

        /// <summary>
        /// 是否发布
        /// </summary>
        public bool IsPublished { get; set; }

        /// <summary>
        /// 发布时间
        /// </summary>
        public DateTime? PublishedAt { get; set; }

        /// <summary>
        /// 发布人信息
        /// </summary>
        public UserInfoResponse? Publisher { get; set; }

        /// <summary>
        /// 排序序号
        /// </summary>
        public int SortOrder { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdatedAt { get; set; }
    }

    #endregion

    #region 归档查询

    /// <summary>
    /// 归档赛事查询响应
    /// </summary>
    public class ArchivedCompetitionResponse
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
        /// 报名人数
        /// </summary>
        public int RegistrationCount { get; set; }

        /// <summary>
        /// 提交作品数
        /// </summary>
        public int WorkCount { get; set; }

        /// <summary>
        /// 结果公布时间
        /// </summary>
        public DateTime? ResultPublishTime { get; set; }

        /// <summary>
        /// 获奖作品列表
        /// </summary>
        public List<AwardedWorkSummary> AwardedWorks { get; set; } = new List<AwardedWorkSummary>();
    }

    /// <summary>
    /// 获奖作品摘要
    /// </summary>
    public class AwardedWorkSummary
    {
        /// <summary>
        /// 作品ID
        /// </summary>
        public int WorkId { get; set; }

        /// <summary>
        /// 作品标题
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// 作者/团队名称
        /// </summary>
        public string AuthorName { get; set; } = string.Empty;

        /// <summary>
        /// 奖项名称
        /// </summary>
        public string AwardName { get; set; } = string.Empty;

        /// <summary>
        /// 奖项等级
        /// </summary>
        public int AwardLevel { get; set; }

        /// <summary>
        /// 最终得分
        /// </summary>
        public decimal FinalScore { get; set; }
    }

    /// <summary>
    /// 归档作品详情响应
    /// </summary>
    public class ArchivedWorkDetailResponse
    {
        /// <summary>
        /// 作品ID
        /// </summary>
        public int Id { get; set; }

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
        /// 赛事信息
        /// </summary>
        public CompetitionListResponse? Competition { get; set; }

        /// <summary>
        /// 作者/团队信息
        /// </summary>
        public AuthorInfoResponse? Author { get; set; }

        /// <summary>
        /// 评分结果
        /// </summary>
        public WorkScoreResult? ScoreResult { get; set; }

        /// <summary>
        /// 获奖信息
        /// </summary>
        public WorkAwardResult? AwardResult { get; set; }

        /// <summary>
        /// 文件列表
        /// </summary>
        public List<WorkFileResponse> Files { get; set; } = new List<WorkFileResponse>();

        /// <summary>
        /// 提交时间
        /// </summary>
        public DateTime? SubmittedAt { get; set; }
    }

    /// <summary>
    /// 作者信息响应
    /// </summary>
    public class AuthorInfoResponse
    {
        /// <summary>
        /// 是否为团队
        /// </summary>
        public bool IsTeam { get; set; }

        /// <summary>
        /// 团队名称（团队报名时）
        /// </summary>
        public string? TeamName { get; set; }

        /// <summary>
        /// 队长信息
        /// </summary>
        public UserInfoResponse? Leader { get; set; }

        /// <summary>
        /// 团队成员列表
        /// </summary>
        public List<UserInfoResponse> Members { get; set; } = new List<UserInfoResponse>();
    }

    #endregion
}
