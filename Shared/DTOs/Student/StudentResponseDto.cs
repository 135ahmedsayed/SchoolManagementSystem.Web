namespace Shared.DTOs.Student;
public class StudentResponseDto
{
#nullable disable
    public int Id { get; set; }
    public string StudentCode { get; set; }
    public string FullName { get; set; }
    public string Phone { get; set; }
    public string ParentPhone { get; set; }
    public string Email { get; set; }

    public DateTime DOB { get; set; }
}
