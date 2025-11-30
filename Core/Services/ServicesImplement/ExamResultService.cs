using Services.Specifications;
using Shared.DTOs.ExamResult;

namespace Services.ServicesImplement;

internal class ExamResultService(IMapper mapper , IUnitOfWork unitOfWork) : IExamResultService
{
    public async Task<ExamResultResponseDto> AddAsync(ExamResultRequestDto dto, CancellationToken cancellationToken = default)
    {
        var examResult = mapper.Map<ExamResult>(dto);
        await unitOfWork.GetRepository<ExamResult,int>().AddAsync(examResult);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<ExamResultResponseDto>(examResult);
    }

    public async Task<decimal> CalculateStudentAverageAsync(int studentId, CancellationToken cancellationToken = default)
    {
        var spec = new ExamResultsByStudentSpec(studentId);
        var list = await unitOfWork.GetRepository<ExamResult, int>().GetAllAsync(spec , cancellationToken);
        if (!list.Any())
            return 0;
        return list.Average(er => er.Score);
    }

    public async Task<IEnumerable<ExamResultResponseDto>> GetExamResultByStudentAsync(int studentId, CancellationToken cancellationToken = default)
    {
        var spec = new ExamResultsByStudentSpec(studentId);
        var list = await unitOfWork.GetRepository<ExamResult, int>().GetAllAsync(spec, cancellationToken);
        return list is null ? throw new ExamResultNotFoundException(studentId) : mapper.Map<IEnumerable<ExamResultResponseDto>>(list);
    }
}
