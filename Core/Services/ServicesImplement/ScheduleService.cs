

using Services.Specifications;
using Shared.DTOs.Schedule;

namespace Services.ServicesImplement;
public class ScheduleService(IUnitOfWork unitOfWork , IMapper mapper) : IScheduleService
{
    #region Create Operations
    public async Task<ScheduleResponseDto> CreateScheduleAsync(CreateScheduleDto dto , CancellationToken cancellationToken = default)
    {
        var schedule = mapper.Map<Schedule>(dto);
        await unitOfWork.GetRepository<Schedule, int>().AddAsync(schedule);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<ScheduleResponseDto>(schedule);
    }

    #endregion

}
