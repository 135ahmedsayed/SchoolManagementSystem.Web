using Shared.DTOs.ClassRoom;
namespace ServicesAbstraction.Contracts;
//role Admin, Receptionist
public interface IClassRoomService
{
    //GetAll ClassRooms
    Task<IEnumerable<ClassRoomResponseDto>> GetAllClassRoomAsync(CancellationToken cancellationToken = default);
    //Get ClassRoom By Id
    Task<ClassRoomResponseDto> GetClassRoomByIdAsync(int id , CancellationToken cancellationToken = default);
    //Create ClassRoom
    Task<ClassRoomResponseDto> CreateClassRoomAsync(CreateAndUpdateClassRoomDto classRoomDto , CancellationToken cancellationToken = default);
    //Update ClassRoom
    Task<ClassRoomResponseDto> UpdateClassRoomAsync(int id, CreateAndUpdateClassRoomDto classRoomDto ,CancellationToken cancellationToken = default);
    //Delete ClassRoom
    Task<bool> DeleteClassRoomAsync(int id, CancellationToken cancellationToken = default);

    Task<bool> AssignStudentsAsync(int classId, IEnumerable<int> studentIds, CancellationToken cancellationToken = default);
}
