using System.ComponentModel.DataAnnotations;

namespace DotNet2009.Data.Entities;

public class Permission
{
    [Key] public int PermissionId { get; set; }
    [MaxLength(50)] public string PermissionName { get; set; }
    [MaxLength(250)] public string Description { get; set; }
    public ICollection<Role> Roles { get; set; } = new List<Role>();
}