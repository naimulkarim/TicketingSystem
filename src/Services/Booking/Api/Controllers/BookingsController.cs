using Booking.Application.Commands;
using Booking.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Booking.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BookingsController : ControllerBase
{
    private readonly IMediator _mediator;
    public BookingsController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBookingCommand cmd, CancellationToken ct)
    {
        var bookingId = await _mediator.Send(cmd, ct);
        return CreatedAtAction(nameof(GetById), new { id = bookingId }, new { id = bookingId });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var booking = await _mediator.Send(new GetBookingByIdQuery(id), ct);
        return booking is null ? NotFound() : Ok(booking);
    }

    [HttpGet("user/{userId:guid}")]
    public async Task<IActionResult> GetByUser(Guid userId, CancellationToken ct)
    {
        var bookings = await _mediator.Send(new GetBookingsByUserQuery(userId), ct);
        return Ok(bookings);
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(Guid id, [FromBody] string reason, CancellationToken ct)
    {
        await _mediator.Send(new CancelBookingCommand(id, reason), ct);
        return NoContent();
    }
}
