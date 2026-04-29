using Microsoft.EntityFrameworkCore;
using CampusCompetitionSystem.Core.Entities;

namespace CampusCompetitionSystem.Infrastructure.Data
{
    /// <summary>
    /// 应用程序数据库上下文
    /// </summary>
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        #region DbSets

        /// <summary>
        /// 用户表
        /// </summary>
        public DbSet<User> Users { get; set; }

        /// <summary>
        /// 角色表
        /// </summary>
        public DbSet<Role> Roles { get; set; }

        /// <summary>
        /// 赛事表
        /// </summary>
        public DbSet<Competition> Competitions { get; set; }

        /// <summary>
        /// 报名表
        /// </summary>
        public DbSet<Registration> Registrations { get; set; }

        /// <summary>
        /// 团队成员表
        /// </summary>
        public DbSet<TeamMember> TeamMembers { get; set; }

        /// <summary>
        /// 作品表
        /// </summary>
        public DbSet<Work> Works { get; set; }

        /// <summary>
        /// 作品文件表
        /// </summary>
        public DbSet<WorkFile> WorkFiles { get; set; }

        /// <summary>
        /// 评委分组表
        /// </summary>
        public DbSet<JudgeGroup> JudgeGroups { get; set; }

        /// <summary>
        /// 评委分组成员表
        /// </summary>
        public DbSet<JudgeGroupMember> JudgeGroupMembers { get; set; }

        /// <summary>
        /// 评委分配表
        /// </summary>
        public DbSet<JudgeAssignment> JudgeAssignments { get; set; }

        /// <summary>
        /// 评分标准表
        /// </summary>
        public DbSet<ScoringCriterion> ScoringCriteria { get; set; }

        /// <summary>
        /// 评分记录表
        /// </summary>
        public DbSet<Score> Scores { get; set; }

        /// <summary>
        /// 分项评分记录表
        /// </summary>
        public DbSet<SubItemScore> SubItemScores { get; set; }

        /// <summary>
        /// 作品最终评分表
        /// </summary>
        public DbSet<WorkFinalScore> WorkFinalScores { get; set; }

        /// <summary>
        /// 奖项设置表
        /// </summary>
        public DbSet<AwardSetting> AwardSettings { get; set; }

        /// <summary>
        /// 获奖记录表
        /// </summary>
        public DbSet<AwardRecord> AwardRecords { get; set; }

        /// <summary>
        /// 进度公示表
        /// </summary>
        public DbSet<ProgressAnnouncement> ProgressAnnouncements { get; set; }

        #endregion

        /// <summary>
        /// 配置模型关系和约束
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            #region 唯一约束

            // 用户名字段唯一
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            // 学号/工号唯一（如果有值）
            modelBuilder.Entity<User>()
                .HasIndex(u => u.StudentNo)
                .IsUnique()
                .HasFilter("[StudentNo] IS NOT NULL");

            // 角色代码唯一
            modelBuilder.Entity<Role>()
                .HasIndex(r => r.RoleCode)
                .IsUnique();

            // 作品盲审编号唯一（如果有值）
            modelBuilder.Entity<Work>()
                .HasIndex(w => w.BlindReviewCode)
                .IsUnique()
                .HasFilter("[BlindReviewCode] IS NOT NULL");

            // 获奖证书编号唯一（如果有值）
            modelBuilder.Entity<AwardRecord>()
                .HasIndex(a => a.CertificateNumber)
                .IsUnique()
                .HasFilter("[CertificateNumber] IS NOT NULL");

            #endregion

            #region 关系配置

            // 用户与角色 - 多对一
            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            // 赛事与组织者 - 多对一
            modelBuilder.Entity<Competition>()
                .HasOne(c => c.Organizer)
                .WithMany(u => u.OrganizedCompetitions)
                .HasForeignKey(c => c.OrganizerId)
                .OnDelete(DeleteBehavior.Restrict);

            // 报名与赛事 - 多对一
            modelBuilder.Entity<Registration>()
                .HasOne(r => r.Competition)
                .WithMany(c => c.Registrations)
                .HasForeignKey(r => r.CompetitionId)
                .OnDelete(DeleteBehavior.Cascade);

            // 报名与用户 - 多对一
            modelBuilder.Entity<Registration>()
                .HasOne(r => r.User)
                .WithMany(u => u.Registrations)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // 报名与审核人 - 多对一
            modelBuilder.Entity<Registration>()
                .HasOne(r => r.ReviewedBy)
                .WithMany()
                .HasForeignKey(r => r.ReviewedById)
                .OnDelete(DeleteBehavior.SetNull);

            // 团队成员与报名 - 多对一
            modelBuilder.Entity<TeamMember>()
                .HasOne(t => t.Registration)
                .WithMany(r => r.TeamMembers)
                .HasForeignKey(t => t.RegistrationId)
                .OnDelete(DeleteBehavior.Cascade);

            // 团队成员与用户 - 多对一
            modelBuilder.Entity<TeamMember>()
                .HasOne(t => t.User)
                .WithMany()
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // 作品与赛事 - 多对一
            modelBuilder.Entity<Work>()
                .HasOne(w => w.Competition)
                .WithMany(c => c.Works)
                .HasForeignKey(w => w.CompetitionId)
                .OnDelete(DeleteBehavior.Cascade);

            // 作品与报名 - 多对一
            modelBuilder.Entity<Work>()
                .HasOne(w => w.Registration)
                .WithMany(r => r.Works)
                .HasForeignKey(w => w.RegistrationId)
                .OnDelete(DeleteBehavior.Restrict);

            // 作品文件与作品 - 多对一
            modelBuilder.Entity<WorkFile>()
                .HasOne(f => f.Work)
                .WithMany(w => w.WorkFiles)
                .HasForeignKey(f => f.WorkId)
                .OnDelete(DeleteBehavior.Cascade);

            // 评委分组与赛事 - 多对一
            modelBuilder.Entity<JudgeGroup>()
                .HasOne(g => g.Competition)
                .WithMany(c => c.JudgeGroups)
                .HasForeignKey(g => g.CompetitionId)
                .OnDelete(DeleteBehavior.Cascade);

            // 评委分组与组长 - 多对一
            modelBuilder.Entity<JudgeGroup>()
                .HasOne(g => g.Leader)
                .WithMany()
                .HasForeignKey(g => g.LeaderId)
                .OnDelete(DeleteBehavior.SetNull);

            // 评委分组成员与分组 - 多对一
            modelBuilder.Entity<JudgeGroupMember>()
                .HasOne(m => m.JudgeGroup)
                .WithMany(g => g.Members)
                .HasForeignKey(m => m.JudgeGroupId)
                .OnDelete(DeleteBehavior.Cascade);

            // 评委分组成员与用户 - 多对一
            modelBuilder.Entity<JudgeGroupMember>()
                .HasOne(m => m.User)
                .WithMany(u => u.JudgeGroups)
                .HasForeignKey(m => m.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // 评委分配与分组 - 多对一
            modelBuilder.Entity<JudgeAssignment>()
                .HasOne(a => a.JudgeGroup)
                .WithMany(g => g.Assignments)
                .HasForeignKey(a => a.JudgeGroupId)
                .OnDelete(DeleteBehavior.Cascade);

            // 评委分配与评委 - 多对一
            modelBuilder.Entity<JudgeAssignment>()
                .HasOne(a => a.Judge)
                .WithMany()
                .HasForeignKey(a => a.JudgeId)
                .OnDelete(DeleteBehavior.Restrict);

            // 评委分配与作品 - 多对一
            modelBuilder.Entity<JudgeAssignment>()
                .HasOne(a => a.Work)
                .WithMany()
                .HasForeignKey(a => a.WorkId)
                .OnDelete(DeleteBehavior.Restrict);

            // 评分标准与赛事 - 多对一
            modelBuilder.Entity<ScoringCriterion>()
                .HasOne(s => s.Competition)
                .WithMany(c => c.ScoringCriteria)
                .HasForeignKey(s => s.CompetitionId)
                .OnDelete(DeleteBehavior.Cascade);

            // 评分记录与作品 - 多对一
            modelBuilder.Entity<Score>()
                .HasOne(s => s.Work)
                .WithMany(w => w.Scores)
                .HasForeignKey(s => s.WorkId)
                .OnDelete(DeleteBehavior.Cascade);

            // 评分记录与评委 - 多对一
            modelBuilder.Entity<Score>()
                .HasOne(s => s.Judge)
                .WithMany(u => u.GivenScores)
                .HasForeignKey(s => s.JudgeId)
                .OnDelete(DeleteBehavior.Restrict);

            // 分项评分与评分记录 - 多对一
            modelBuilder.Entity<SubItemScore>()
                .HasOne(s => s.Score)
                .WithMany(sc => sc.SubItemScores)
                .HasForeignKey(s => s.ScoreId)
                .OnDelete(DeleteBehavior.Cascade);

            // 分项评分与评分标准 - 多对一
            modelBuilder.Entity<SubItemScore>()
                .HasOne(s => s.ScoringCriterion)
                .WithMany(c => c.SubItemScores)
                .HasForeignKey(s => s.ScoringCriterionId)
                .OnDelete(DeleteBehavior.Restrict);

            // 作品最终评分与作品 - 一对一
            modelBuilder.Entity<WorkFinalScore>()
                .HasOne(f => f.Work)
                .WithOne(w => w.FinalScore)
                .HasForeignKey<WorkFinalScore>(f => f.WorkId)
                .OnDelete(DeleteBehavior.Cascade);

            // 奖项设置与赛事 - 多对一
            modelBuilder.Entity<AwardSetting>()
                .HasOne(a => a.Competition)
                .WithMany(c => c.AwardSettings)
                .HasForeignKey(a => a.CompetitionId)
                .OnDelete(DeleteBehavior.Cascade);

            // 获奖记录与赛事 - 多对一
            modelBuilder.Entity<AwardRecord>()
                .HasOne(a => a.Competition)
                .WithMany(c => c.AwardRecords)
                .HasForeignKey(a => a.CompetitionId)
                .OnDelete(DeleteBehavior.Cascade);

            // 获奖记录与作品 - 一对一
            modelBuilder.Entity<AwardRecord>()
                .HasOne(a => a.Work)
                .WithOne(w => w.AwardRecord)
                .HasForeignKey<AwardRecord>(a => a.WorkId)
                .OnDelete(DeleteBehavior.Restrict);

            // 获奖记录与奖项设置 - 多对一
            modelBuilder.Entity<AwardRecord>()
                .HasOne(a => a.AwardSetting)
                .WithMany(s => s.AwardRecords)
                .HasForeignKey(a => a.AwardSettingId)
                .OnDelete(DeleteBehavior.Restrict);

            // 进度公示与赛事 - 多对一（可选）
            modelBuilder.Entity<ProgressAnnouncement>()
                .HasOne(p => p.Competition)
                .WithMany()
                .HasForeignKey(p => p.CompetitionId)
                .OnDelete(DeleteBehavior.SetNull);

            // 进度公示与发布人 - 多对一
            modelBuilder.Entity<ProgressAnnouncement>()
                .HasOne(p => p.Publisher)
                .WithMany()
                .HasForeignKey(p => p.PublisherId)
                .OnDelete(DeleteBehavior.SetNull);

            #endregion

            #region 种子数据

            // 角色种子数据
            modelBuilder.Entity<Role>().HasData(
                new Role { Id = 1, RoleName = "系统管理员", RoleCode = SystemRoles.Admin, Description = "系统最高权限管理员" },
                new Role { Id = 2, RoleName = "赛事组织者", RoleCode = SystemRoles.Organizer, Description = "负责发布和管理赛事" },
                new Role { Id = 3, RoleName = "评委", RoleCode = SystemRoles.Judge, Description = "负责评审作品和打分" },
                new Role { Id = 4, RoleName = "学生", RoleCode = SystemRoles.Student, Description = "可以报名参赛和提交作品" }
            );

            // 默认管理员账户（密码：Admin123!）
            // 使用 BCrypt 加密：$2a$11$exampleHashForDemoPurposeOnly
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Username = "admin",
                    PasswordHash = "$2a$11$rqQN3JvXl8H7K9L0M1N2O3P4Q5R6S7T8U9V0W1X2Y3Z4",
                    RealName = "系统管理员",
                    Email = "admin@campus.edu",
                    Phone = "13800138000",
                    RoleId = 1,
                    StudentNo = "ADMIN001",
                    Department = "教务处",
                    IsActive = true,
                    CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Unspecified)
                }
            );

            #endregion
        }
    }
}
