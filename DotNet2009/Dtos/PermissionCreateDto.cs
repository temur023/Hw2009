using DotNet2009.Data.Entities;

namespace DotNet2009.Dtos;

public class PermissionCreateDto
{
     public int PermissionId { get; set; }
     public string PermissionName { get; set; }
     public string Description { get; set; }

     public Permission ConvertToPermission()
     {
          return new Permission()
          {
               PermissionId = this.PermissionId,
               PermissionName = this.PermissionName,
               Description = this.Description
          };
     }
}