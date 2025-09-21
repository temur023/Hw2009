using DotNet2009.Data.Entities;

namespace DotNet2009.Dtos;

public class RoleGetDto
{
    public int RoleId { get; set; }
    public string RoleName { get; set; }

    public RoleGetDto() {}

    public RoleGetDto(Role role)
    {
        RoleId = role.RoleId;
        RoleName = role.RoleName;
    }
}