using DotNet2009.Data;
using DotNet2009.Dtos;
using Microsoft.EntityFrameworkCore;

namespace DotNet2009.Services;

public class RoleService(DataContext context):IRoleService
{
    public List<RoleGetDto> GetAll()
    {
        var roles = context.Roles.Select(r => new RoleGetDto(r)).ToList();
        return roles;
    }

    public RoleGetDto GetById(int id)
    {
        var exists = context.Roles.Find(id);
        if (exists == null) throw new Exception("No Role Found!");
        return new RoleGetDto(exists);
    }

    public RoleGetDto Add(RoleCreateDto role)
    {
        var entity = role.ConvertToRole();
        context.Roles.Add(entity);
        context.SaveChanges();
        return new RoleGetDto()
        {
            RoleId = role.RoleId,
            RoleName = entity.RoleName
        };
    }

    public RoleGetDto Update(RoleCreateDto role)
    {
        var exists = context.Roles.Find(role.RoleId);
        if (exists == null) throw new Exception("No Role Found!");
        exists.RoleName = role.RoleName;
        context.SaveChanges();
        return new RoleGetDto(exists);
    }

    public bool Delete(int id)
    {
        var exists = context.Roles.Find(id);
        if (exists == null) throw new Exception("No Role Found!");
        context.Roles.Remove(exists);
        context.SaveChanges();
        return true;
    }
    public bool AddPermissionToRole(int permissionId, int roleId)
    {
        var role = context.Roles.Include(r => r.Permissions).FirstOrDefault(r => r.RoleId == roleId);
        var permission = context.Permissions.Find(permissionId);
        if (role == null || permission == null) return false;
        if (!role.Permissions.Contains(permission))
        {
            role.Permissions.Add(permission);
            context.SaveChanges();
        }
        return true;
    }
    public bool RemovePermissionFromRole(int permissionId, int roleId)
    {
        var role = context.Roles.Include(r => r.Permissions).FirstOrDefault(r => r.RoleId == roleId);
        var permission = context.Permissions.Find(permissionId);
        if (role == null || permission == null) return false;
        if (role.Permissions.Contains(permission))
        {
            role.Permissions.Remove(permission);
            context.SaveChanges();
        }
        return true;
    }
}