namespace SchoolManagement.Application.DTOs;

public class CreateClassDto
{
    public string ClassName { get; set; }
    public string? ClassCode { get; set; }
    public int TeacherUserId { get; set; }
    public int SchoolId { get; set; }
}
