using System.ComponentModel.DataAnnotations;

namespace DotNet2009.Data.Entities;

public class Role
{
    [Key] public int RoleId { get; set; }
    [MaxLength(50)] public string RoleName { get; set; }
    public ICollection<User> Users { get; set; } = new List<User>();
    public ICollection<Permission> Permissions { get; set; } = new List<Permission>();
}