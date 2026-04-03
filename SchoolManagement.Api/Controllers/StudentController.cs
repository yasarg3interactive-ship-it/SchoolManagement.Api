using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using SchoolManagement.Application.DTOs;
using SchoolManagement.Application.Interfaces;
using System.Security.Claims;

namespace SchoolManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]  
public class StudentController : ControllerBase
{
    private readonly IStudentService _service;
    private readonly IClassService _classService;

    public StudentController(IStudentService service, IClassService classService)
    {
        _service = service;
        _classService = classService;
    }

    private string? GetUserEmail() => User.FindFirst(ClaimTypes.Email)?.Value;
    private string? GetUserRole() => User.FindFirst(ClaimTypes.Role)?.Value;

    
    [Authorize(Roles = "Teacher,SuperAdmin")]
    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _service.GetAllAsync());

    [Authorize(Roles = "Student")]
    [HttpGet("me")]
    public async Task<IActionResult> GetMyProfile()
    {
        var email = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
        var student = await _service.GetByEmailAsync(email);
        if (student == null) return NotFound("Student profile not found");
        return Ok(student);
    }

     
    [Authorize(Roles = "Teacher,SuperAdmin")]
    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
        => Ok(await _service.GetByIdAsync(id));
 
    [Authorize(Roles = "Teacher,SuperAdmin")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateStudentDto dto)
    {
        // Teacher can only create students in their own classes
        if (GetUserRole() == "Teacher")
        {
            var classDto = await _classService.GetByIdAsync(dto.ClassId);
            if (classDto == null) return BadRequest("Invalid ClassId");
            
            var teacherEmail = GetUserEmail();
            if (classDto.TeacherEmail != teacherEmail)
                return Forbid("You can only create students in your own classes");
        }
        
        return Ok(await _service.CreateAsync(dto));
    }

   
    [Authorize(Roles = "Teacher,SuperAdmin")]
    [HttpPost("{id}/add-points")]
    public async Task<IActionResult> AddPoints(int id, int points)
    {
        // Teacher can only add points to students in their own classes
        if (GetUserRole() == "Teacher")
        {
            var student = await _service.GetByIdAsync(id);
            if (student == null) return NotFound();
            
            // Get all classes taught by this teacher
            var allClasses = await _classService.GetAllAsync();
            var teacherEmail = GetUserEmail();
            var teacherClassNames = allClasses.Where(c => c.TeacherEmail == teacherEmail).Select(c => c.ClassName).ToList();
            
            if (!teacherClassNames.Contains(student.ClassName))
                return Forbid("You can only add points to students in your own classes");
        }
        
        return Ok(await _service.AddPoints(id, points));
    }

 
    [Authorize(Roles = "Teacher,SuperAdmin")]
    [HttpPost("{id}/swap")]
    public async Task<IActionResult> SwapStudent(int id, int newClassId)
    {
        // Teacher can only swap students to their own classes
        if (GetUserRole() == "Teacher")
        {
            var newClass = await _classService.GetByIdAsync(newClassId);
            if (newClass == null) return BadRequest("Invalid newClassId");
            
            var teacherEmail = GetUserEmail();
            if (newClass.TeacherEmail != teacherEmail)
                return Forbid("You can only swap students to your own classes");
        }
        
        return Ok(await _service.SwapStudent(id, newClassId));
    }

   
    [Authorize(Roles = "Teacher,SuperAdmin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] CreateStudentDto dto)
    {
        // Teacher can only update students in their own classes
        if (GetUserRole() == "Teacher")
        {
            var student = await _service.GetByIdAsync(id);
            if (student == null) return NotFound();
            
            var classDto = await _classService.GetByIdAsync(dto.ClassId);
            if (classDto == null) return BadRequest("Invalid ClassId");
            
            // Get teacher's email to find their classes
            var teacherEmail = GetUserEmail();
            var allClasses = await _classService.GetAllAsync();
            var teacherClassIds = allClasses.Where(c => c.TeacherEmail == teacherEmail).Select(c => c.Id).ToList();
            
            if (!teacherClassIds.Contains(dto.ClassId))
                return Forbid("You can only assign students to your own classes");
        }
        
        return Ok(await _service.UpdateAsync(id, dto));
    }
     
    [Authorize(Roles = "Teacher,SuperAdmin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        // Teacher can only delete students in their own classes
        if (GetUserRole() == "Teacher")
        {
            var student = await _service.GetByIdAsync(id);
            if (student == null) return NotFound();
            
            var allClasses = await _classService.GetAllAsync();
            var teacherEmail = GetUserEmail();
            var teacherClassNames = allClasses.Where(c => c.TeacherEmail == teacherEmail).Select(c => c.ClassName).ToList();
            
            if (!teacherClassNames.Contains(student.ClassName))
                return Forbid("You can only delete students in your own classes");
        }
        
        return Ok(await _service.DeleteAsync(id));
    }
 
    [Authorize(Roles = "Teacher,SuperAdmin")]
    [HttpPatch("{id}/status")]
    public async Task<IActionResult> ActivateDeactivate(int id, bool isActive)
    {
        // Teacher can only activate/deactivate students in their own classes
        if (GetUserRole() == "Teacher")
        {
            var student = await _service.GetByIdAsync(id);
            if (student == null) return NotFound();
            
            var allClasses = await _classService.GetAllAsync();
            var teacherEmail = GetUserEmail();
            var teacherClassNames = allClasses.Where(c => c.TeacherEmail == teacherEmail).Select(c => c.ClassName).ToList();
            
            if (!teacherClassNames.Contains(student.ClassName))
                return Forbid("You can only change status of students in your own classes");
        }
        
        return Ok(await _service.ActivateDeactivate(id, isActive));
    }
}