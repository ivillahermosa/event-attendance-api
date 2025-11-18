using Attendance.Domain.Entities.Common;
using Attendance.Domain.ValueObjects;

namespace Attendance.Domain.Events;

public class AttendanceMarkedDomainEvent(
    AttendanceId attendanceId,
    Guid userId,
    Guid eventId,
    DateTime attendedAt) : IDomainEvent
{
    public AttendanceId AttendanceId { get; } = attendanceId;
    public Guid UserId { get; } = userId;
    public Guid EventId { get; } = eventId;
    public DateTime AttendedAt { get; } = attendedAt;
}