namespace Shared.DTOs.Student;
public class CreateStudentDto
{
#nullable disable
    public string StudentCode { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Gender { get; set; }
    public string NationalId { get; set; }
    public string Phone { get; set; }
    public string ParentPhone { get; set; }
    public string Address { get; set; }
    public DateTime DOB { get; set; }
    public string Email { get; set; }
    public string password { get; set; }

    public int ClassRoomId { get; set; }
    public int DepartmentId { get; set; }

}
