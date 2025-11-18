using Asp.Versioning;
using Attendance.Application.Commands.Attendance;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Net.Mime;

namespace Attendance.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/attendance")]
[Tags("Attendance")]
public class AttendanceController(IMediator mediator) : ControllerBase
{
    /// <summary>
    /// Attend a client to an event
    /// </summary>
    /// <remarks>
    /// Attend a user then returns the new attendance Id.
    /// </remarks>
    /// <returns>The newly created customer ID.</returns>
    /// <response code="201">Attendance successfully created.</response>
    /// <response code="400">Invalid input payload.</response>
    /// <response code="422">Validation errors from business/domain rules.</response>
    /// <response code="500">Internal server error.</response>
    [HttpPost]
    [Consumes(MediaTypeNames.Application.Json)]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create([FromBody][Required] AttendUserCommand command)
    {
        return null;
    }
}
