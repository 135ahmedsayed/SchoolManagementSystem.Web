using Domain.Models.IdentityModule;

namespace Domain.Models.SchoolEntity;

public class Teacher : BaseEntity<int>
{
#nullable disable

    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string NationalId { get; set; }
    public string Phone { get; set; }
    public string Specialization { get; set; } // مادة التدريس
    public decimal Salary { get; set; }
    public string Email { get; set; }


    public int DepartmentId { get; set; }
    public Department Department { get; set; }
    public ICollection<Schedule> Schedules { get; set; } = [];
    public ICollection<Subject> Subjects { get; set; } = [];

    //Auth
    public int UserId { get; set; }
    public User User { get; set; }
}
