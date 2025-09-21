using System.ComponentModel.DataAnnotations;

namespace DotNet2009.Data.Entities;

public class User
{
    [Key] 
    public int UserId { get; set; }
    [MaxLength(60)] 
    public string UserName { get; set; }
    [MaxLength(50)]
    public string Password { get; set; }
    [EmailAddress] 
    public string Email { get; set; }
    
    public ICollection<Role> Roles { get; set; } = new List<Role>();
}