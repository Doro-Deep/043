using System.ComponentModel;
using System.Reflection;

namespace CampusCompetitionSystem.Core.Extensions
{
    /// <summary>
    /// 枚举扩展方法
    /// </summary>
    public static class EnumExtensions
    {
        /// <summary>
        /// 获取枚举的描述信息
        /// </summary>
        public static string GetDescription(this Enum value)
        {
            var field = value.GetType().GetField(value.ToString());
            var attribute = field?.GetCustomAttribute<DescriptionAttribute>();
            return attribute?.Description ?? value.ToString();
        }

        /// <summary>
        /// 获取赛事状态名称
        /// </summary>
        public static string GetStatusName(this CompetitionStatus status)
        {
            return status switch
            {
                CompetitionStatus.Draft => "草稿",
                CompetitionStatus.Registration => "报名中",
                CompetitionStatus.Submission => "作品提交中",
                CompetitionStatus.Reviewing => "评审中",
                CompetitionStatus.Completed => "已结束",
                CompetitionStatus.Cancelled => "已取消",
                _ => "未知"
            };
        }

        /// <summary>
        /// 获取报名状态名称
        /// </summary>
        public static string GetStatusName(this RegistrationStatus status)
        {
            return status switch
            {
                RegistrationStatus.Pending => "待审核",
                RegistrationStatus.Approved => "已通过",
                RegistrationStatus.Rejected => "已拒绝",
                RegistrationStatus.Cancelled => "已取消",
                _ => "未知"
            };
        }

        /// <summary>
        /// 获取作品状态名称
        /// </summary>
        public static string GetStatusName(this WorkStatus status)
        {
            return status switch
            {
                WorkStatus.Draft => "草稿",
                WorkStatus.Submitted => "已提交",
                WorkStatus.Reviewing => "评审中",
                WorkStatus.Reviewed => "已评审",
                WorkStatus.Archived => "已归档",
                _ => "未知"
            };
        }

        /// <summary>
        /// 获取公告类型名称
        /// </summary>
        public static string GetTypeName(this AnnouncementType type)
        {
            return type switch
            {
                AnnouncementType.General => "一般公告",
                AnnouncementType.Registration => "报名通知",
                AnnouncementType.ReviewProgress => "评审进度",
                AnnouncementType.ResultPublication => "结果公示",
                AnnouncementType.Important => "重要通知",
                _ => "未知"
            };
        }
    }
}
