using DotNet2009.Data;
using DotNet2009.Dtos;
using Microsoft.EntityFrameworkCore;

namespace DotNet2009.Services;

public class UserService(DataContext context):IUserService
{
    public List<UserGetDto> GetAll()
    {
        var users = context.Users.Select(u => new UserGetDto(u)).ToList();
        return users;
    }

    public UserGetDto GetById(int id)
    {
        var exists = context.Users.Find(id);
        if (exists == null) throw new Exception("No Users Found!");
        return new UserGetDto(exists);
    }

    public UserGetDto Add(UserCreateDto user)
    {
        var entity = user.ConvertToUser();
        context.Users.Add(entity);
        context.SaveChanges();
        return new UserGetDto()
        {
            UserId = user.UserId,
            UserName = entity.UserName,
            Email = entity.Email,
            Password = entity.Password
        };
    }

    public UserGetDto Update(UserCreateDto user)
    {
        var exists = context.Users.Find(user.UserId);
        if (exists == null) throw new Exception("No Users Found!");
        
        exists.UserName = user.UserName;
        exists.Email = user.Email;
        exists.Password = user.Password;
        
        context.SaveChanges();
        
        return new UserGetDto(exists);
    }

    public bool Delete(int id)
    {
        var exists = context.Users.Find(id);
        if (exists == null) throw new Exception("No Users Found!");
        context.Users.Remove(exists);
        context.SaveChanges();
        return true;
    }

    public bool AddRoleToUser(int userId, int roleId)
    {
        var user = context.Users.Include(u => u.Roles).FirstOrDefault(u => u.UserId == userId);
        var role = context.Roles.Find(roleId);
        if (user == null || role == null) return false;
        if (!user.Roles.Contains(role))
        {
            user.Roles.Add(role);
            context.SaveChanges();
        }
        return true;
    }

    public bool RemoveRoleFromUser(int userId, int roleId)
    {
        var user = context.Users.Include(u => u.Roles).FirstOrDefault(u => u.UserId == userId);
        var role = context.Roles.Find(roleId);
        if (user == null || role == null) return false;
        if (user.Roles.Contains(role))
        {
            user.Roles.Remove(role);
            context.SaveChanges();
        }

        return true;
    }
}