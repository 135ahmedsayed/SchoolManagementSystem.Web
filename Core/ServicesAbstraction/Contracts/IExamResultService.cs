using Shared.DTOs.ExamResult;

namespace ServicesAbstraction.Contracts;
//role Teacher, Admin ,receptionist
public interface IExamResultService
{
    Task<ExamResultResponseDto> AddAsync(ExamResultRequestDto dto , CancellationToken cancellationToken = default);
    Task<IEnumerable<ExamResultResponseDto>> GetExamResultByStudentAsync(int studentId , CancellationToken cancellationToken = default);
    Task<decimal> CalculateStudentAverageAsync(int studentId, CancellationToken cancellationToken = default);
}
