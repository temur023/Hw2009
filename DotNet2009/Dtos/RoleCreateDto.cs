using DotNet2009.Data.Entities;

namespace DotNet2009.Dtos;

public class RoleCreateDto
{
    public int RoleId { get; set; }
    public string RoleName { get; set; }

    public Role ConvertToRole()
    {
        return new Role()
        {
            RoleId = this.RoleId,
            RoleName = this.RoleName
        };
    }
}