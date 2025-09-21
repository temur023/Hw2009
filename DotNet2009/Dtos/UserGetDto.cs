using DotNet2009.Data.Entities;

namespace DotNet2009.Dtos;

public class UserGetDto
{
    public int UserId { get; set; }
    public string UserName { get; set; }
    public string Password { get; set; }
    public string Email { get; set; }

    public UserGetDto() {}

    public UserGetDto(User user)
    {
        UserId = user.UserId;
        UserName = user.UserName;
        Password = user.Password;
        Email = user.Email;
    }
}