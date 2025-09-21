using DotNet2009.Dtos;

namespace DotNet2009.Services;

public interface IRoleService
{
    public List<RoleGetDto> GetAll();
    public RoleGetDto GetById(int id);
    public RoleGetDto Add(RoleCreateDto role);
    public RoleGetDto Update(RoleCreateDto role);
    public bool Delete(int id);
    public bool AddPermissionToRole(int permissionId, int roleId);
    public bool RemovePermissionFromRole(int permissionId, int roleId);
}