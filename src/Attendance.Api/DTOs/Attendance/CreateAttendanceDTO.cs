namespace Attendance.Api.DTOs.Attendance;

public record CreateAttendanceDTO
(
    Guid EventId,
    Guid ClientId
);
