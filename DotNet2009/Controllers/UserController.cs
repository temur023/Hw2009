using DotNet2009.Dtos;
using DotNet2009.Services;
using Microsoft.AspNetCore.Mvc;

namespace DotNet2009.Controllers;

[ApiController]
[Route("[controller]")]
public class UserController(IUserService user):Controller
{
    [HttpGet("Get-All")]
    public IActionResult GetAll()
    {
        return Ok(user.GetAll());
    }

    [HttpGet("Get-By-Id")]
    public IActionResult GetById(int id)
    {
        return Ok(user.GetById(id));
    }

    [HttpPost("Add")]
    [Consumes("multipart/form-data")]
    public IActionResult Add([FromForm] UserCreateDto users)
    {
        return Ok(user.Add(users));
    }
    [HttpPut("Update")]
    [Consumes("multipart/form-data")]
    public IActionResult Update([FromForm] UserCreateDto users)
    {
        return Ok(user.Update(users));
    }

    [HttpDelete]
    public IActionResult Delete(int id)
    {
        return Ok(user.Delete(id));
    }

    [HttpPost("Assign-role")]
    public IActionResult AssignRole(int userid, int roleid)
    {
        var succes = user.AddRoleToUser(userid, roleid);
        if (!succes) return BadRequest("User or Role not found, or already assigned!");
        return Ok("Role assigned successfully!");
    }
    [HttpPost("Remove-role")]
    public IActionResult RemoveRole(int userid, int roleid)
    {
        var succes = user.RemoveRoleFromUser(userid, roleid);
        if (!succes) return BadRequest("User or Role not found, or not assigned!");
        return Ok("Role removed successfully!");
    }
}