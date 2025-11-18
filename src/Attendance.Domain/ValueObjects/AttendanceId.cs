namespace Attendance.Domain.ValueObjects;

public sealed record AttendanceId(Guid Value)
{
    public static AttendanceId New() => new(Guid.NewGuid());
}
