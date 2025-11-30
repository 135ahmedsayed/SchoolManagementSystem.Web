namespace Shared.DTOs.Attendance;
public class AttendanceRequestDto
{
    public int StudentId { get; set; }
    public DateTime Date { get; set; }
    public bool IsPresent { get; set; }
}
