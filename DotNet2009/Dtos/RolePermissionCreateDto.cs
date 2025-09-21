using DotNet2009.Data.Entities;

namespace DotNet2009.Dtos;

public class RolePermissionCreateDto
{
    public int RPermissionId { get; set; }
    public int RoleId { get; set; }
    public int PermissionId { get; set; }

    public RolePermission ConvertToRPermission()
    {
        return new RolePermission()
        {
            RPermissionId = this.RPermissionId,
            RoleId = this.RoleId,
            PermissionId = this.PermissionId
        };
    }
}