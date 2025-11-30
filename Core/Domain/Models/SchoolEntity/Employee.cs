using Domain.Models.IdentityModule;

namespace Domain.Models.SchoolEntity;
public class Employee : BaseEntity<int>
{
#nullable disable
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string NationalId { get; set; }   // الرقم القومي
    public string Phone { get; set; }
    public string Address { get; set; }
    public string Email { get; set; }
    public string Role { get; set; }    // Admin, Teacher, Reception...

    public DateTime HireDate { get; set; }
    public decimal Salary { get; set; }

    //Auth
    public int UserId { get; set; }
    public User User { get; set; }
}
