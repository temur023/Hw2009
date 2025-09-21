using DotNet2009.Data;
using DotNet2009.Dtos;

namespace DotNet2009.Services;

public class PermissionService(DataContext context):IPermissionService
{
    public List<PermissionGetDto> GetAll()
    {
        var permission = context.Permissions.Select(p => new PermissionGetDto(p)).ToList();
        return permission;
    }

    public PermissionGetDto GetById(int id)
    {
        var exists = context.Permissions.Find(id);
        if (exists == null) throw new Exception("No Permission Found!");
        return new PermissionGetDto(exists);
    }

    public PermissionGetDto Add(PermissionCreateDto permission)
    {
        var entity = permission.ConvertToPermission();
        context.Permissions.Add(entity);
        context.SaveChanges();
        return new PermissionGetDto()
        {
            Description = entity.Description,
            PermissionId = permission.PermissionId,
            PermissionName = entity.PermissionName
        };
    }

    public PermissionGetDto Update(PermissionCreateDto permission)
    {
        var exists = context.Permissions.Find(permission.PermissionId);
        if (exists == null) throw new Exception("No Permission Found!");
        exists.PermissionName = permission.PermissionName;
        exists.Description = permission.Description;
        context.SaveChanges();
        return new PermissionGetDto(exists);
    }

    public bool Delete(int id)
    {
        var exists = context.Permissions.Find(id);
        if (exists == null) throw new Exception("No Permission Found!");
        context.Permissions.Remove(exists);
        context.SaveChanges();
        return true;
    }
}