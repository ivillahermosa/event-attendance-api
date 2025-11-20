using Attendance.Domain.Entities.Common;
using Attendance.Domain.ValueObjects;

namespace Attendance.Domain.Events;

public class AttendanceMarkedDomainEvent(
    AttendanceId attendanceId,
    Guid clientId,
    Guid eventId,
    DateTime attendedAt,
    Guid createdBy) : IDomainEvent
{
    public AttendanceId AttendanceId { get; } = attendanceId;
    public Guid UserId { get; } = clientId;
    public Guid EventId { get; } = eventId;
    public DateTime AttendedAt { get; } = attendedAt;
    public Guid CreatedBy { get; } = createdBy;
}