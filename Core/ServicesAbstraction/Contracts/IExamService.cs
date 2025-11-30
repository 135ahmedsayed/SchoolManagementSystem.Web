using System.Threading;
using Shared.DTOs.Exam;
namespace ServicesAbstraction.Contracts;
//role Admin, Teacher, Receptionist
public interface IExamService
{
    Task<IEnumerable<ExamResponseDto>> GetAllExamAsync(CancellationToken cancellationToken = default);
    Task<ExamResponseDto> GetByExamIdAsync(int id , CancellationToken cancellationToken = default);
    Task<ExamResponseDto> CreateExamAsync(CreateExamDto dto , CancellationToken cancellationToken = default);
    Task<ExamResponseDto> UpdateExamAsync(int id, UpdateExamDto dto , CancellationToken cancellationToken = default);
    Task<bool> DeleteExamAsync(int id , CancellationToken cancellationToken = default);
    public Task<bool> AssignToClassAsync(int examId, int classId , CancellationToken cancellationToken = default);
}
