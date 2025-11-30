using Shared.DTOs.Employee;

namespace ServicesAbstraction.Contracts;
//role Admin, receptionist
public interface IEmployeeService
{
    Task<IEnumerable<EmployeeResponseDto>> GetAllEmployeesAsync(CancellationToken cancellationToken = default);
    Task<EmployeeResponseDto> GetEmployeeByIdAsync(int id , CancellationToken cancellationToken = default);
    Task<EmployeeResponseDto> CreateEmployeeAsync(EmployeeRequestDto employeeRequestDto , CancellationToken cancellationToken = default);
    Task<EmployeeResponseDto> UpdateEmployeeAsync(int id, EmployeeRequestDto employeeRequestDto , CancellationToken cancellationToken = default);
    Task<bool> DeleteEmployeeAsync(int id, CancellationToken cancellationToken = default);
}
