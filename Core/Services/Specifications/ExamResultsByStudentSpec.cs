
namespace Services.Specifications;

public class ExamResultsByStudentSpec : BaseSpecifications<ExamResult , int>
{
    public ExamResultsByStudentSpec(int studentId)
       : base(er => er.StudentId == studentId)
    {
        AddIncludes(er => er.Student);
        AddIncludes(er => er.Exam);
    }
}
