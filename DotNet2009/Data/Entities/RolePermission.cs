using System.ComponentModel.DataAnnotations;

namespace DotNet2009.Data.Entities;

public class RolePermission
{
    [Key] public int RPermissionId { get; set; }
    public int RoleId { get; set; }
    public int PermissionId { get; set; }
    public Role Role { get; set; }
    public Permission Permission { get; set; }
}