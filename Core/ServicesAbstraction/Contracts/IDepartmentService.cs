using Shared.DTOs.Department;

namespace ServicesAbstraction.Contracts;
//role Admin, receptionist
public interface IDepartmentService
{
    Task<IEnumerable<DepartmentResponseDto>> GetAllDepartmentsAsync(CancellationToken cancellationToken = default);
    Task<DepartmentResponseDto> GetDepartmentByIdAsync(int id , CancellationToken cancellationToken = default);
    Task<DepartmentResponseDto> CreateDepartmentAsync(DepartmentRequestDto departmentRequestDto , CancellationToken cancellationToken = default);
    Task<DepartmentResponseDto> UpdateDepartmentAsync(int id, DepartmentRequestDto departmentRequestDto, CancellationToken cancellationToken = default);
    Task<bool> DeleteDepartmentAsync(int id, CancellationToken cancellationToken = default);
}
