using System.ComponentModel.DataAnnotations;

namespace CampusCompetitionSystem.Core.DTOs
{
    #region 评委分组

    /// <summary>
    /// 创建评委分组请求
    /// </summary>
    public class CreateJudgeGroupRequest
    {
        /// <summary>
        /// 赛事ID
        /// </summary>
        [Required(ErrorMessage = "赛事ID不能为空")]
        public int CompetitionId { get; set; }

        /// <summary>
        /// 分组名称
        /// </summary>
        [Required(ErrorMessage = "分组名称不能为空")]
        [StringLength(100, ErrorMessage = "分组名称不能超过100个字符")]
        public string GroupName { get; set; } = string.Empty;

        /// <summary>
        /// 分组描述
        /// </summary>
        [StringLength(500, ErrorMessage = "分组描述不能超过500个字符")]
        public string? Description { get; set; }

        /// <summary>
        /// 组长ID
        /// </summary>
        public int? LeaderId { get; set; }

        /// <summary>
        /// 评委成员ID列表
        /// </summary>
        public List<int>? JudgeUserIds { get; set; }
    }

    /// <summary>
    /// 添加评委到分组请求
    /// </summary>
    public class AddJudgesToGroupRequest
    {
        /// <summary>
        /// 评委用户ID列表
        /// </summary>
        [Required(ErrorMessage = "评委ID列表不能为空")]
        public List<int> JudgeUserIds { get; set; } = new List<int>();
    }

    /// <summary>
    /// 评委分组响应
    /// </summary>
    public class JudgeGroupResponse
    {
        /// <summary>
        /// 分组ID
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// 赛事ID
        /// </summary>
        public int CompetitionId { get; set; }

        /// <summary>
        /// 分组名称
        /// </summary>
        public string GroupName { get; set; } = string.Empty;

        /// <summary>
        /// 分组描述
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// 组长ID
        /// </summary>
        public int? LeaderId { get; set; }

        /// <summary>
        /// 组长姓名
        /// </summary>
        public string? LeaderName { get; set; }

        /// <summary>
        /// 成员数量
        /// </summary>
        public int MemberCount { get; set; }

        /// <summary>
        /// 分配的作品数量
        /// </summary>
        public int AssignedWorkCount { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }

    /// <summary>
    /// 评委分组详情响应
    /// </summary>
    public class JudgeGroupDetailResponse
    {
        /// <summary>
        /// 分组ID
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// 赛事ID
        /// </summary>
        public int CompetitionId { get; set; }

        /// <summary>
        /// 分组名称
        /// </summary>
        public string GroupName { get; set; } = string.Empty;

        /// <summary>
        /// 分组描述
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// 组长信息
        /// </summary>
        public UserInfoResponse? Leader { get; set; }

        /// <summary>
        /// 成员列表
        /// </summary>
        public List<UserInfoResponse> Members { get; set; } = new List<UserInfoResponse>();

        /// <summary>
        /// 分配的作品列表
        /// </summary>
        public List<JudgeAssignmentResponse> Assignments { get; set; } = new List<JudgeAssignmentResponse>();

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }

    /// <summary>
    /// 评委分配响应
    /// </summary>
    public class JudgeAssignmentResponse
    {
        /// <summary>
        /// 分配ID
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// 作品ID
        /// </summary>
        public int WorkId { get; set; }

        /// <summary>
        /// 作品标题
        /// </summary>
        public string WorkTitle { get; set; } = string.Empty;

        /// <summary>
        /// 盲审编号
        /// </summary>
        public string? BlindReviewCode { get; set; }

        /// <summary>
        /// 评委ID
        /// </summary>
        public int JudgeId { get; set; }

        /// <summary>
        /// 评委姓名
        /// </summary>
        public string JudgeName { get; set; } = string.Empty;

        /// <summary>
        /// 是否已评分
        /// </summary>
        public bool IsScored { get; set; }

        /// <summary>
        /// 评分时间
        /// </summary>
        public DateTime? ScoredAt { get; set; }

        /// <summary>
        /// 分配时间
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }

    #endregion

    #region 作品分配

    /// <summary>
    /// 自动分配作品请求
    /// </summary>
    public class AutoAssignWorksRequest
    {
        /// <summary>
        /// 每组分配的作品数量
        /// </summary>
        [Range(1, 100, ErrorMessage = "每组分配的作品数量要在1-100之间")]
        public int WorksPerGroup { get; set; } = 10;

        /// <summary>
        /// 每个作品分配给多少个评委
        /// </summary>
        [Range(1, 10, ErrorMessage = "每个作品分配的评委数量要在1-10之间")]
        public int JudgesPerWork { get; set; } = 3;

        /// <summary>
        /// 是否随机分配
        /// </summary>
        public bool RandomAssignment { get; set; } = true;
    }

    #endregion

    #region 排名与获奖

    /// <summary>
    /// 排名统计响应
    /// </summary>
    public class RankingResponse
    {
        /// <summary>
        /// 排名
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// 作品ID
        /// </summary>
        public int WorkId { get; set; }

        /// <summary>
        /// 作品标题
        /// </summary>
        public string WorkTitle { get; set; } = string.Empty;

        /// <summary>
        /// 盲审编号
        /// </summary>
        public string? BlindReviewCode { get; set; }

        /// <summary>
        /// 作者/团队名称
        /// </summary>
        public string AuthorName { get; set; } = string.Empty;

        /// <summary>
        /// 平均分
        /// </summary>
        public decimal AverageScore { get; set; }

        /// <summary>
        /// 去掉最高分最低分后的平均分
        /// </summary>
        public decimal TrimmedAverageScore { get; set; }

        /// <summary>
        /// 评委数量
        /// </summary>
        public int JudgeCount { get; set; }

        /// <summary>
        /// 标准差
        /// </summary>
        public decimal StandardDeviation { get; set; }

        /// <summary>
        /// 获奖信息（如果已评定）
        /// </summary>
        public string? AwardName { get; set; }
    }

    /// <summary>
    /// 奖项设置请求
    /// </summary>
    public class CreateAwardSettingRequest
    {
        /// <summary>
        /// 赛事ID
        /// </summary>
        [Required(ErrorMessage = "赛事ID不能为空")]
        public int CompetitionId { get; set; }

        /// <summary>
        /// 奖项名称
        /// </summary>
        [Required(ErrorMessage = "奖项名称不能为空")]
        [StringLength(50, ErrorMessage = "奖项名称不能超过50个字符")]
        public string AwardName { get; set; } = string.Empty;

        /// <summary>
        /// 奖项等级（数字越小等级越高）
        /// </summary>
        [Required(ErrorMessage = "奖项等级不能为空")]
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
    }

    /// <summary>
    /// 奖项设置响应
    /// </summary>
    public class AwardSettingResponse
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
        /// 奖项名称
        /// </summary>
        public string AwardName { get; set; } = string.Empty;

        /// <summary>
        /// 奖项等级
        /// </summary>
        public int AwardLevel { get; set; }

        /// <summary>
        /// 名额数量
        /// </summary>
        public int Quota { get; set; }

        /// <summary>
        /// 最低分数要求
        /// </summary>
        public decimal MinimumScore { get; set; }

        /// <summary>
        /// 排序序号
        /// </summary>
        public int SortOrder { get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        public bool IsEnabled { get; set; }

        /// <summary>
        /// 已获奖数量
        /// </summary>
        public int AwardedCount { get; set; }
    }

    /// <summary>
    /// 获奖记录响应
    /// </summary>
    public class AwardRecordResponse
    {
        /// <summary>
        /// 获奖记录ID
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
        /// 作品ID
        /// </summary>
        public int WorkId { get; set; }

        /// <summary>
        /// 作品标题
        /// </summary>
        public string WorkTitle { get; set; } = string.Empty;

        /// <summary>
        /// 作者/团队名称
        /// </summary>
        public string AuthorName { get; set; } = string.Empty;

        /// <summary>
        /// 奖项设置ID
        /// </summary>
        public int AwardSettingId { get; set; }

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

        /// <summary>
        /// 公示时间
        /// </summary>
        public DateTime? PublishedAt { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }

    #endregion
}
