namespace Shared.DTOs.Schedule;

public class UpdateScheduleDto
{
#nullable disable
    public string StartTime { get; set; }
    public string EndTime { get; set; }

    public int TeacherId { get; set; }
}
