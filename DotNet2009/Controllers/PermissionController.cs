using DotNet2009.Data;
using DotNet2009.Dtos;
using DotNet2009.Services;
using Microsoft.AspNetCore.Mvc;

namespace DotNet2009.Controllers;
[ApiController]
[Route("[controller]")]
public class PermissionController(IPermissionService permission):Controller
{
    [HttpGet("Get-All")]
    public IActionResult GetAll()
    {
        return Ok(permission.GetAll());
    }

    [HttpGet("Get-By-Id")]
    public IActionResult GetById(int id)
    {
        return Ok(permission.GetById(id));
    }

    [HttpPost("Add")]
    public IActionResult Add([FromBody] PermissionCreateDto permissions)
    {
        return Ok(permission.Add(permissions));
    }
    [HttpPut("Update")]
    public IActionResult Update([FromBody] PermissionCreateDto permissions)
    {
        return Ok(permission.Update(permissions));
    }

    [HttpDelete]
    public IActionResult Delete(int id)
    {
        return Ok(permission.Delete(id));
    }
}