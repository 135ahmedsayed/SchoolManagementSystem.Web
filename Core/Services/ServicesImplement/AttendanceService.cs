using Services.Specifications;
using Shared.DTOs.Attendance;

namespace Services.ServicesImplement;
public class AttendanceService(IUnitOfWork unitOfWork , IMapper mapper) : IAttendanceService
{
    #region CRUD Operations
    public async Task<bool> MarkAsync(AttendanceRequestDto dto, CancellationToken cancellationToken = default)
    {
        var attendance = mapper.Map<Attendance>(dto);
        if (attendance == null)
            return false;
        else
            await unitOfWork.GetRepository<Attendance, int>().AddAsync(attendance);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
#endregion
    //////////////////////////////////////////////////////////////////////////////////
    ///use cases
    public async Task<IEnumerable<AttendanceResponseDto>> GetAttendanceByStudentIdAsync(int studentId, CancellationToken cancellationToken = default)
    {
        var spec = new AttendanceByStudentSpec(studentId);
        var attendances =await unitOfWork.GetRepository<Attendance, int>()
            .GetAllAsync(spec , cancellationToken);
        var attendanceDtos = mapper.Map<IEnumerable<AttendanceResponseDto>>(attendances);
        return attendances is null ? throw new AttendanceNotFoundException(studentId) : attendanceDtos;
    }
}
