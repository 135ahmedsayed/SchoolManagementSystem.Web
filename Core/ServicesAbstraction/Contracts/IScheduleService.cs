using Shared.DTOs.Schedule;
using System.Threading.Tasks;

namespace ServicesAbstraction.Contracts;
//role Admin, Receptionist
public interface IScheduleService
{
    Task<ScheduleResponseDto> CreateScheduleAsync(CreateScheduleDto dto, CancellationToken cancellationToken = default);

}
