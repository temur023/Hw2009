using DotNet2009.Dtos;

namespace DotNet2009.Services;

public interface IUserService
{
    public List<UserGetDto> GetAll();
    public UserGetDto GetById(int id);
    public UserGetDto Add(UserCreateDto user);
    public UserGetDto Update(UserCreateDto user);
    public bool Delete(int id);
    public bool AddRoleToUser(int userId, int roleId);
    public bool RemoveRoleFromUser(int userId, int roleId);
}