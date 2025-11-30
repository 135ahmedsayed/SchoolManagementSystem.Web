using Shared.DTOs.Attendance;

namespace ServicesAbstraction.Contracts;
//role Teacher, Admin , Student , Receptionist
public interface IAttendanceService
{
    Task<bool> MarkAsync(AttendanceRequestDto dto ,CancellationToken cancellationToken = default);
    Task<IEnumerable<AttendanceResponseDto>> GetAttendanceByStudentIdAsync(int studentId ,CancellationToken cancellationToken);
}
