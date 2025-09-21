using DotNet2009.Data.Entities;

namespace DotNet2009.Dtos;

public class UserRoleCreateDto
{
    public int URoleId { get; set; }
    public int UserId { get; set; }
    public int RoleId { get; set; }

    public UserRole ConverToUserRole()
    {
        return new UserRole()
        {
            URoleId = this.URoleId,
            UserId = this.UserId,
            RoleId = this.RoleId
        };
    }
}