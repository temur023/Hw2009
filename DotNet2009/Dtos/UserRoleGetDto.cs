using DotNet2009.Data.Entities;

namespace DotNet2009.Dtos;

public class UserRoleGetDto
{ 
    public int URoleId { get; set; }
    public int UserId { get; set; }
    public int RoleId { get; set; }
    
    public UserRoleGetDto(){}

    public UserRoleGetDto(UserRole userRole)
    {
        URoleId = userRole.URoleId;
        UserId = userRole.UserId;
        RoleId = userRole.RoleId;
    }
}