using DotNet2009.Data.Entities;
using DotNet2009.Dtos;

namespace DotNet2009.Services;

public interface IPermissionService
{
    public List<PermissionGetDto> GetAll();
    public PermissionGetDto GetById(int id);
    public PermissionGetDto Add(PermissionCreateDto permission);
    public PermissionGetDto Update(PermissionCreateDto permission);
    public bool Delete(int id);
}