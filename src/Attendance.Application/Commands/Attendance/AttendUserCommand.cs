
using MediatR;

namespace Attendance.Application.Commands.Attendance;

public record AttendUserCommand(
    Guid EventId, 
    Guid UserId, 
    DateTime AttendedAt
) : IRequest<bool>;

