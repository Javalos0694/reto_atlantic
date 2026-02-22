using EventService.Api.Models;
using EventService.Application.Events.Commands.CreateEvent;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventService.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class EventsController : ControllerBase
{
    private readonly IMediator _mediator;

    public EventsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(CreateEventResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<CreateEventResponse>> Create([FromBody] CreateEventRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateEventCommand(
            request.Name,
            request.Date,
            request.Location,
            request.Zones.Select(z => new ZoneInput(z.Name, z.Price, z.Capacity)).ToList());

        var eventId = await _mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(Create), new CreateEventResponse(eventId));
    }

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(List<EventDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<EventDto>>> GetEvents(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new EventService.Application.Events.Queries.GetEvents.GetEventsQuery(), cancellationToken);
        var dtos = result.Select(e => new EventDto(
            e.Id,
            e.Name,
            e.Date,
            e.Location,
            e.Zones.Select(z => new ZoneDto(z.Id, z.Name, z.Price, z.Capacity)).ToList())).ToList();
        return Ok(dtos);
    }
}
