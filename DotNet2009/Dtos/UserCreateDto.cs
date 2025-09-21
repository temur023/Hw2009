using DotNet2009.Data.Entities;

namespace DotNet2009.Dtos;

public class UserCreateDto
{
    public int UserId { get; set; }
    public string UserName { get; set; }
    public string Password { get; set; }
    public string Email { get; set; }

    public User ConvertToUser()
    {
        return new User()
        {
            UserId = this.UserId,
            UserName = this.UserName,
            Password = this.Password,
            Email = this.Email
        };
    }
}