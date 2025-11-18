
using Attendance.Domain.Entities.Common;
using Attendance.Domain.Events;
using Attendance.Domain.ValueObjects;

namespace Attendance.Domain.Entities.Attendance;

public class Attendance : AggregateRoot<AttendanceId>
{

    private Attendance() : base(default!) { } // for ef core

    public Guid UserId { get; private set; }
    public Guid EventId { get; private set; }
    public DateTime AttendedAt { get; set; }


    // Business rule: One attendance record per user-event pair
    public static Attendance Create(Guid userId, Guid eventId, DateTime attendedAt)
    {
        if (userId == Guid.Empty)
            throw new ArgumentNullException("Invalid user ID.");

        if (eventId == Guid.Empty)
            throw new ArgumentNullException("Invalid event ID.");

        if (attendedAt > DateTime.UtcNow)
            throw new ArgumentOutOfRangeException("Cannot mark attendance for future date");

        var attendance = new Attendance
        {
            UserId = userId,
            EventId = eventId,
            AttendedAt = attendedAt
        };

        attendance.AddDomainEvent(new AttendanceMarkedDomainEvent(
            attendance.Id,
            attendance.UserId,
            attendance.EventId,
            attendance.AttendedAt
        ));

        return attendance;
    }
}
