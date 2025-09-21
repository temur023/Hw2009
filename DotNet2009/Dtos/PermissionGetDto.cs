using DotNet2009.Data.Entities;

namespace DotNet2009.Dtos;

public class PermissionGetDto
{
    public int PermissionId { get; set; }
    public string PermissionName { get; set; }
    public string Description { get; set; }
    
    public PermissionGetDto(){}

    public PermissionGetDto(Permission permission)
    {
        PermissionId = permission.PermissionId;
        PermissionName = permission.PermissionName;
        Description = this.Description;
    }
}