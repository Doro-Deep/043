using System.ComponentModel.DataAnnotations;

namespace CampusCompetitionSystem.Core.Entities
{
    /// <summary>
    /// 角色实体 - 定义系统中的权限角色
    /// </summary>
    public class Role
    {
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// 角色名称
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string RoleName { get; set; } = string.Empty;

        /// <summary>
        /// 角色代码（用于程序判断）
        /// </summary>
        [Required]
        [MaxLength(20)]
        public string RoleCode { get; set; } = string.Empty;

        /// <summary>
        /// 角色描述
        /// </summary>
        [MaxLength(200)]
        public string? Description { get; set; }

        /// <summary>
        /// 导航属性 - 拥有该角色的用户
        /// </summary>
        public virtual ICollection<User> Users { get; set; } = new List<User>();
    }

    /// <summary>
    /// 系统角色常量定义
    /// </summary>
    public static class SystemRoles
    {
        /// <summary>
        /// 系统管理员 - 最高权限，可管理所有用户和系统配置
        /// </summary>
        public const string Admin = "Admin";

        /// <summary>
        /// 赛事组织者 - 发布赛事、管理报名、设置评分标准、查看统计结果
        /// </summary>
        public const string Organizer = "Organizer";

        /// <summary>
        /// 评委 - 盲审作品、分项打分
        /// </summary>
        public const string Judge = "Judge";

        /// <summary>
        /// 学生 - 报名赛事、提交作品、查看结果
        /// </summary>
        public const string Student = "Student";
    }
}
