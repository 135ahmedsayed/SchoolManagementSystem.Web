namespace Services.Specifications;

public class AttendanceByStudentSpec : BaseSpecifications<Attendance, int>
{
    public AttendanceByStudentSpec(int studentId) : base(p => p.StudentId == studentId)
    {
        AddOrderByDescending(p => p.Id);

        ApplyPaging(0, 4); // First item
    }
}
