using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using SchoolManagement.Application.DTOs;
using SchoolManagement.Application.Interfaces;
using System.Security.Claims;

namespace SchoolManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]  
public class ClassController : ControllerBase
{
    private readonly IClassService _service;

    public ClassController(IClassService service)
    {
        _service = service;
    }

    private string? GetUserEmail() => User.FindFirst(ClaimTypes.Email)?.Value;
    private string? GetUserRole() => User.FindFirst(ClaimTypes.Role)?.Value;

   
    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _service.GetAllAsync());

    
    [Authorize(Roles = "Teacher,SuperAdmin")]
    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
        => Ok(await _service.GetByIdAsync(id));
 
    [Authorize(Roles = "Teacher,SuperAdmin")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateClassDto dto)
        => Ok(await _service.CreateAsync(dto));

   
    [Authorize(Roles = "Teacher,SuperAdmin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] CreateClassDto dto)
    {
        // Teacher can only update their own classes
        if (GetUserRole() == "Teacher")
        {
            var existingClass = await _service.GetByIdAsync(id);
            if (existingClass == null) return NotFound();
            
            var teacherEmail = GetUserEmail();
            if (existingClass.TeacherEmail != teacherEmail)
                return Forbid("You can only update your own classes");
        }
        
        return Ok(await _service.UpdateAsync(id, dto));
    }

     
    [Authorize(Roles = "Teacher,SuperAdmin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        // Teacher can only delete their own classes
        if (GetUserRole() == "Teacher")
        {
            var existingClass = await _service.GetByIdAsync(id);
            if (existingClass == null) return NotFound();
            
            var teacherEmail = GetUserEmail();
            if (existingClass.TeacherEmail != teacherEmail)
                return Forbid("You can only delete your own classes");
        }
        
        return Ok(await _service.DeleteAsync(id));
    }
}