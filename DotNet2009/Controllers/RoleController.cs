using DotNet2009.Dtos;
using DotNet2009.Services;
using Microsoft.AspNetCore.Mvc;

namespace DotNet2009.Controllers;
[ApiController]
[Route("[controller]")]
public class RoleController(IRoleService role):Controller
{
    [HttpGet("Get-All")]
    public IActionResult GetAll()
    {
        return Ok(role.GetAll());
    }

    [HttpGet("Get-By-Id")]
    public IActionResult GetById(int id)
    {
        return Ok(role.GetById(id));
    }

    [HttpPost("Add")]
    [Consumes("multipart/form-data")]
    public IActionResult Add([FromForm] RoleCreateDto roles)
    {
        return Ok(role.Add(roles));
    }
    [HttpPut("Update")]
    [Consumes("multipart/form-data")]
    public IActionResult Update([FromForm] RoleCreateDto roles)
    {
        return Ok(role.Update(roles));
    }

    [HttpDelete]
    public IActionResult Delete(int id)
    {
        return Ok(role.Delete(id));
    }
    [HttpPost("Assign-Permission")]
    public IActionResult AssignRole(int permissionid, int roleid)
    {
        var succes = role.AddPermissionToRole(roleid, permissionid);
        if (!succes) return BadRequest("Permission or Role not found, or already assigned!");
        return Ok("Permission assigned successfully!");
    }
    [HttpPost("Remove-permission")]
    public IActionResult RemoveRole(int permissionid, int roleid)
    {
        var succes = role.RemovePermissionFromRole(roleid, permissionid);
        if (!succes) return BadRequest("Permission or Role not found, or not assigned!");
        return Ok("Permission removed successfully!");
    }
}