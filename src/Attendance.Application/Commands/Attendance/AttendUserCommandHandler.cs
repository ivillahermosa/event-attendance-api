using MediatR;

namespace Attendance.Application.Commands.Attendance;

public class AttendUserCommandHandler : IRequestHandler<AttendUserCommand, bool>
{
    public Task<bool> Handle(AttendUserCommand request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
