using DotNet2009.Data.Entities;

namespace DotNet2009.Dtos;

public class RolePermissionGetDto
{
    public int RPermissionId { get; set; }
    public int RoleId { get; set; }
    public int PermissionId { get; set; }
    
    public RolePermissionGetDto(){}

    public RolePermissionGetDto(RolePermission rolePermission)
    {
        RPermissionId = rolePermission.RPermissionId;
        RoleId = rolePermission.RoleId;
        PermissionId = rolePermission.PermissionId;
    }
}