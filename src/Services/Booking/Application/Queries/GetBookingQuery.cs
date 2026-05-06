using Booking.Domain.Repositories;
using MediatR;

namespace Booking.Application.Queries;

// ── DTOs ──────────────────────────────────────────────────────────────────────
public record BookingDto(
    Guid Id, Guid EventId, Guid UserId,
    string SeatNumber, decimal TotalAmount, string Currency,
    string Status, DateTime CreatedAtUtc, DateTime? ConfirmedAtUtc);

// ── Queries ───────────────────────────────────────────────────────────────────
public record GetBookingByIdQuery(Guid BookingId) : IRequest<BookingDto?>;
public record GetBookingsByUserQuery(Guid UserId) : IRequest<List<BookingDto>>;

// ── Handlers ──────────────────────────────────────────────────────────────────
public class GetBookingByIdHandler : IRequestHandler<GetBookingByIdQuery, BookingDto?>
{
    private readonly IBookingRepository _repo;

    public GetBookingByIdHandler(IBookingRepository repo) => _repo = repo;

    public async Task<BookingDto?> Handle(GetBookingByIdQuery query, CancellationToken ct)
    {
        var booking = await _repo.GetByIdAsync(query.BookingId, ct);
        return booking is null ? null : Map(booking);
    }

    private static BookingDto Map(Domain.Aggregates.Booking b) => new(
        b.Id, b.EventId, b.UserId, b.SeatNumber,
        b.TotalAmount, b.Currency, b.Status.ToString(),
        b.CreatedAtUtc, b.ConfirmedAtUtc);
}

public class GetBookingsByUserHandler : IRequestHandler<GetBookingsByUserQuery, List<BookingDto>>
{
    private readonly IBookingRepository _repo;

    public GetBookingsByUserHandler(IBookingRepository repo) => _repo = repo;

    public async Task<List<BookingDto>> Handle(GetBookingsByUserQuery query, CancellationToken ct)
    {
        var bookings = await _repo.GetByUserIdAsync(query.UserId, ct);
        return bookings.Select(b => new BookingDto(
            b.Id, b.EventId, b.UserId, b.SeatNumber,
            b.TotalAmount, b.Currency, b.Status.ToString(),
            b.CreatedAtUtc, b.ConfirmedAtUtc)).ToList();
    }
}
