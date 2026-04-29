using CampusCompetitionSystem.Core.DTOs;
using CampusCompetitionSystem.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace CampusCompetitionSystem.Core.Extensions
{
    /// <summary>
    /// 实体到DTO映射扩展方法
    /// </summary>
    public static class MappingExtensions
    {
        #region 用户相关

        /// <summary>
        /// 映射用户实体到用户信息响应
        /// </summary>
        public static UserInfoResponse ToUserInfoResponse(this User user)
        {
            return new UserInfoResponse
            {
                Id = user.Id,
                Username = user.Username,
                RealName = user.RealName,
                Email = user.Email,
                Phone = user.Phone,
                RoleId = user.RoleId,
                RoleCode = user.Role?.RoleCode ?? SystemRoles.Student,
                RoleName = user.Role?.RoleName ?? "学生",
                StudentNo = user.StudentNo,
                Department = user.Department,
                Major = user.Major,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt,
                LastLoginAt = user.LastLoginAt
            };
        }

        #endregion

        #region 赛事相关

        /// <summary>
        /// 映射赛事实体到列表响应
        /// </summary>
        public static CompetitionListResponse ToCompetitionListResponse(this Competition competition)
        {
            return new CompetitionListResponse
            {
                Id = competition.Id,
                Title = competition.Title,
                Description = competition.Description,
                CoverImageUrl = competition.CoverImageUrl,
                Category = competition.Category,
                Level = competition.Level,
                Status = competition.Status,
                StatusName = ((CompetitionStatus)competition.Status).GetStatusName(),
                OrganizerId = competition.OrganizerId,
                OrganizerName = competition.Organizer?.RealName ?? string.Empty,
                RegistrationStartTime = competition.RegistrationStartTime,
                RegistrationEndTime = competition.RegistrationEndTime,
                SubmissionEndTime = competition.SubmissionEndTime,
                ResultPublishTime = competition.ResultPublishTime,
                CreatedAt = competition.CreatedAt
            };
        }

        /// <summary>
        /// 映射赛事实体到详情响应
        /// </summary>
        public static CompetitionDetailResponse ToCompetitionDetailResponse(this Competition competition)
        {
            return new CompetitionDetailResponse
            {
                Id = competition.Id,
                Title = competition.Title,
                Description = competition.Description,
                DetailContent = competition.DetailContent,
                CoverImageUrl = competition.CoverImageUrl,
                Category = competition.Category,
                Level = competition.Level,
                Status = competition.Status,
                StatusName = ((CompetitionStatus)competition.Status).GetStatusName(),
                Organizer = competition.Organizer?.ToUserInfoResponse(),
                Timeline = new CompetitionTimeline
                {
                    RegistrationStartTime = competition.RegistrationStartTime,
                    RegistrationEndTime = competition.RegistrationEndTime,
                    SubmissionStartTime = competition.SubmissionStartTime,
                    SubmissionEndTime = competition.SubmissionEndTime,
                    ReviewStartTime = competition.ReviewStartTime,
                    ReviewEndTime = competition.ReviewEndTime,
                    ResultPublishTime = competition.ResultPublishTime
                },
                Settings = new CompetitionSettings
                {
                    MaxParticipants = competition.MaxParticipants,
                    MaxWorksPerUser = competition.MaxWorksPerUser,
                    IsTeamCompetition = competition.IsTeamCompetition,
                    MaxTeamSize = competition.MaxTeamSize,
                    EnableBlindReview = competition.EnableBlindReview,
                    EnableSubItemScoring = competition.EnableSubItemScoring
                },
                Statistics = new CompetitionStatistics
                {
                    RegistrationCount = competition.Registrations?.Count ?? 0,
                    ApprovedCount = competition.Registrations?.Count(r => r.Status == (int)RegistrationStatus.Approved) ?? 0,
                    WorkCount = competition.Works?.Count ?? 0,
                    JudgeGroupCount = competition.JudgeGroups?.Count ?? 0,
                    JudgeCount = competition.JudgeGroups?.Sum(g => g.Members?.Count ?? 0) ?? 0,
                    ScoredCount = 0
                },
                CreatedAt = competition.CreatedAt,
                UpdatedAt = competition.UpdatedAt
            };
        }

        #endregion

        #region 报名相关

        /// <summary>
        /// 映射报名实体到列表响应
        /// </summary>
        public static RegistrationListResponse ToRegistrationListResponse(this Registration registration)
        {
            return new RegistrationListResponse
            {
                Id = registration.Id,
                CompetitionId = registration.CompetitionId,
                CompetitionTitle = registration.Competition?.Title ?? string.Empty,
                UserId = registration.UserId,
                UserName = registration.User?.RealName ?? string.Empty,
                UserStudentNo = registration.User?.StudentNo,
                UserDepartment = registration.User?.Department,
                TeamName = registration.TeamName,
                IsTeam = !string.IsNullOrEmpty(registration.TeamName),
                TeamMemberCount = registration.TeamMembers?.Count ?? 0,
                Status = registration.Status,
                StatusName = ((RegistrationStatus)registration.Status).GetStatusName(),
                ReviewedById = registration.ReviewedById,
                ReviewedByName = registration.ReviewedBy?.RealName,
                ReviewComment = registration.ReviewComment,
                ReviewedAt = registration.ReviewedAt,
                CreatedAt = registration.CreatedAt
            };
        }

        /// <summary>
        /// 映射团队成员到响应
        /// </summary>
        public static TeamMemberResponse ToTeamMemberResponse(this TeamMember member)
        {
            return new TeamMemberResponse
            {
                Id = member.Id,
                UserId = member.UserId,
                Username = member.User?.Username ?? string.Empty,
                RealName = member.User?.RealName ?? string.Empty,
                StudentNo = member.User?.StudentNo,
                Department = member.User?.Department,
                RoleInTeam = member.RoleInTeam,
                IsLeader = member.IsLeader
            };
        }

        #endregion

        #region 作品相关

        /// <summary>
        /// 映射作品实体到列表响应
        /// </summary>
        public static WorkListResponse ToWorkListResponse(this Work work)
        {
            var authorName = work.Registration?.TeamName ?? work.Registration?.User?.RealName ?? string.Empty;

            return new WorkListResponse
            {
                Id = work.Id,
                CompetitionId = work.CompetitionId,
                CompetitionTitle = work.Competition?.Title ?? string.Empty,
                RegistrationId = work.RegistrationId,
                Title = work.Title,
                Description = work.Description,
                BlindReviewCode = work.BlindReviewCode,
                Status = work.Status,
                StatusName = ((WorkStatus)work.Status).GetStatusName(),
                AuthorName = authorName,
                FileCount = work.WorkFiles?.Count ?? 0,
                SubmittedAt = work.SubmittedAt,
                CreatedAt = work.CreatedAt
            };
        }

        /// <summary>
        /// 映射作品文件到响应
        /// </summary>
        public static WorkFileResponse ToWorkFileResponse(this WorkFile file)
        {
            return new WorkFileResponse
            {
                Id = file.Id,
                FileName = file.FileName,
                FileSize = file.FileSize,
                ContentType = file.ContentType,
                Description = file.Description,
                CreatedAt = file.CreatedAt
            };
        }

        #endregion

        #region 评分标准相关

        /// <summary>
        /// 映射评分标准到响应
        /// </summary>
        public static ScoringCriterionResponse ToScoringCriterionResponse(this ScoringCriterion criterion)
        {
            return new ScoringCriterionResponse
            {
                Id = criterion.Id,
                CompetitionId = criterion.CompetitionId,
                ItemName = criterion.ItemName,
                Description = criterion.Description,
                Weight = criterion.Weight,
                MaxScore = criterion.MaxScore,
                SortOrder = criterion.SortOrder,
                IsEnabled = criterion.IsEnabled
            };
        }

        #endregion

        #region 评委相关

        /// <summary>
        /// 映射评委分组到列表响应
        /// </summary>
        public static JudgeGroupResponse ToJudgeGroupResponse(this JudgeGroup group)
        {
            return new JudgeGroupResponse
            {
                Id = group.Id,
                CompetitionId = group.CompetitionId,
                GroupName = group.GroupName,
                Description = group.Description,
                LeaderId = group.LeaderId,
                LeaderName = group.Leader?.RealName,
                MemberCount = group.Members?.Count ?? 0,
                AssignedWorkCount = group.Assignments?.Count ?? 0,
                CreatedAt = group.CreatedAt
            };
        }

        /// <summary>
        /// 映射评委分配到响应
        /// </summary>
        public static JudgeAssignmentResponse ToJudgeAssignmentResponse(this JudgeAssignment assignment)
        {
            return new JudgeAssignmentResponse
            {
                Id = assignment.Id,
                WorkId = assignment.WorkId,
                WorkTitle = assignment.Work?.Title ?? string.Empty,
                BlindReviewCode = assignment.Work?.BlindReviewCode,
                JudgeId = assignment.JudgeId,
                JudgeName = assignment.Judge?.RealName ?? string.Empty,
                IsScored = assignment.IsScored,
                ScoredAt = assignment.ScoredAt,
                CreatedAt = assignment.CreatedAt
            };
        }

        #endregion

        #region 奖项相关

        /// <summary>
        /// 映射奖项设置到响应
        /// </summary>
        public static AwardSettingResponse ToAwardSettingResponse(this AwardSetting setting)
        {
            return new AwardSettingResponse
            {
                Id = setting.Id,
                CompetitionId = setting.CompetitionId,
                AwardName = setting.AwardName,
                AwardLevel = setting.AwardLevel,
                Quota = setting.Quota,
                MinimumScore = setting.MinimumScore,
                SortOrder = setting.SortOrder,
                IsEnabled = setting.IsEnabled,
                AwardedCount = setting.AwardRecords?.Count ?? 0
            };
        }

        /// <summary>
        /// 映射获奖记录到响应
        /// </summary>
        public static AwardRecordResponse ToAwardRecordResponse(this AwardRecord record)
        {
            return new AwardRecordResponse
            {
                Id = record.Id,
                CompetitionId = record.CompetitionId,
                CompetitionTitle = record.Competition?.Title ?? string.Empty,
                WorkId = record.WorkId,
                WorkTitle = record.Work?.Title ?? string.Empty,
                AuthorName = record.Work?.Registration?.TeamName ?? 
                            record.Work?.Registration?.User?.RealName ?? string.Empty,
                AwardSettingId = record.AwardSettingId,
                AwardName = record.AwardSetting?.AwardName ?? string.Empty,
                AwardLevel = record.AwardSetting?.AwardLevel ?? 999,
                FinalRank = record.FinalRank,
                FinalScore = record.FinalScore,
                CertificateNumber = record.CertificateNumber,
                IsPublished = record.IsPublished,
                PublishedAt = record.PublishedAt,
                CreatedAt = record.CreatedAt
            };
        }

        #endregion

        #region 公告相关

        /// <summary>
        /// 映射公告到列表响应
        /// </summary>
        public static AnnouncementListResponse ToAnnouncementListResponse(this ProgressAnnouncement announcement)
        {
            return new AnnouncementListResponse
            {
                Id = announcement.Id,
                CompetitionId = announcement.CompetitionId,
                CompetitionTitle = announcement.Competition?.Title,
                Title = announcement.Title,
                Summary = announcement.Content?.Length > 100 
                    ? announcement.Content[..100] + "..." 
                    : announcement.Content,
                Type = announcement.Type,
                TypeName = ((AnnouncementType)announcement.Type).GetTypeName(),
                IsTop = announcement.IsTop,
                IsPublished = announcement.IsPublished,
                PublishedAt = announcement.PublishedAt,
                PublisherId = announcement.PublisherId,
                PublisherName = announcement.Publisher?.RealName,
                CreatedAt = announcement.CreatedAt,
                UpdatedAt = announcement.UpdatedAt
            };
        }

        #endregion
    }
}
