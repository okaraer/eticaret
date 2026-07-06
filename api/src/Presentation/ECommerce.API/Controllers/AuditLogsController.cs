using ECommerce.Application.Features.AuditLogs.Queries;
using ECommerce.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

[ApiController]
[Route("api/auditlogs")]
[Authorize(Roles = "Admin")]
public sealed class AuditLogsController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuditLogsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<AuditLog>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<AuditLog>>> GetAuditLogs()
    {
        var result = await _mediator.Send(new GetAuditLogsQuery());
        return Ok(result);
    }
}
