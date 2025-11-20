
using Attendance.Domain.Entities.Common;
using Attendance.Domain.Events;
using Attendance.Domain.ValueObjects;

namespace Attendance.Domain.Entities.Attendance;

public class Attendance : AggregateRoot<AttendanceId>
{

    private Attendance() : base(default!) { } // for ef core

    public Guid ClientId { get; private set; }
    public Guid EventId { get; private set; }
    public DateTime AttendedAt { get; set; }
    public Guid CreatedBy { get; set; }


    // Business rule: One attendance record per user-event pair
    public static Attendance Create(Guid clientId, Guid eventId, DateTime attendedAt, Guid createdBy)
    {
        if (clientId == Guid.Empty)
            throw new ArgumentNullException("Invalid user ID.");

        if (eventId == Guid.Empty)
            throw new ArgumentNullException("Invalid event ID.");

        if (attendedAt > DateTime.UtcNow)
            throw new ArgumentException("Cannot mark attendance for future date");

        var attendance = new Attendance
        {
            ClientId = clientId,
            EventId = eventId,
            AttendedAt = attendedAt,
            CreatedBy = createdBy
        };

        attendance.AddDomainEvent(new AttendanceMarkedDomainEvent(
            attendance.Id,
            attendance.ClientId,
            attendance.EventId,
            attendance.AttendedAt,
            attendance.CreatedBy
        ));

        return attendance;
    }
}
