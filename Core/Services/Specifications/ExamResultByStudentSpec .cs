

using Domain.Models.SchoolEntity;

namespace Services.Specifications;

public class ExamResultByStudentSpec : BaseSpecifications<ExamResult,int>
{
    public ExamResultByStudentSpec(int studentId)
         : base(er => er.StudentId == studentId)
    {
        ApplyPaging(0, 1); // First item
    }
}
