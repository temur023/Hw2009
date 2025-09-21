using System.ComponentModel.DataAnnotations;

namespace DotNet2009.Data.Entities;

public class UserRole
{
    [Key] public int URoleId { get; set; }
    public int UserId { get; set; }
    public int RoleId { get; set; }
    public User User { get; set; }
    public Role Role { get; set; }
}