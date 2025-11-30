namespace Shared.DTOs.Attendance;

public class AttendanceResponseDto
{
#nullable disable
    public int Id { get; set; }
    public string StudentName { get; set; }
    public string Date { get; set; }
    public bool IsPresent { get; set; }
}
