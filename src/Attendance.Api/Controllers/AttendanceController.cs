using Asp.Versioning;
using Attendance.Api.DTOs.Attendance;
using Attendance.Application.Commands.Attendance;
using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Net.Mime;

namespace Attendance.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/attendance")]
[Tags("Attendance")]
public class AttendanceController(IMapper mapper, IMediator mediator) : ControllerBase
{
    private readonly IMapper _mapper = mapper;
    private readonly IMediator _mediator = mediator;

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
    public async Task<IActionResult> Create([FromBody][Required] CreateAttendanceDTO request)
    {
        var command = _mapper.Map<AttendUserCommand>(request);

        var result = await _mediator.Send(command);

        return CreatedAtAction(nameof(GetAttendanceById), new { Id = result}, result);
    }

    /// <summary>
    /// Get attendance details by Id
    /// </summary>
    /// <param name="id"></param>
    /// <returns>Attendance details from Id</returns>
    [HttpGet("attendanceId")]
    [Consumes(MediaTypeNames.Application.Json)]
    [Produces(MediaTypeNames.Application.Json)]
    public async Task<IActionResult> GetAttendanceById(Guid id)
    {
        return Ok();
    }
}
