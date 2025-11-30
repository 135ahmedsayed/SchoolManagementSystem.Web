namespace Shared.DTOs.Teacher;
public class CreateTeacherDto
{
#nullable disable
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }
    public string Specialization { get; set; }
    public string password { get; set; }
    public string Role { get; set; }
    public decimal Salary { get; set; }
    public int DepartmentId { get; set; }

}
