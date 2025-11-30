using Domain.Models.IdentityModule;

namespace Domain.Models.SchoolEntity;
public class Student : BaseEntity<int>
{
#nullable disable
    public string StudentCode { get; set; }  // رقم الجلوس
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public DateTime DOB { get; set; } // تاريخ الانضمام
    public Gender Gender { get; set; }
    public string NationalId { get; set; }  //رقم القومي
    public string Address { get; set; }
    public string ParentPhone { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }

    public int ClassRoomId { get; set; }
    public ClassRoom ClassRoom { get; set; }
    public int DepartmentId { get; set; }
    public Department Department { get; set; }

    public ICollection<Attendance> Attendances { get; set; }  = [];
    public ICollection<ExamResult> ExamResults { get; set; }  = [];
    public ICollection<Payment> Payments { get; set; } = [];

    //Auth
    public int UserId { get; set; }
    public User User { get; set; }
}

