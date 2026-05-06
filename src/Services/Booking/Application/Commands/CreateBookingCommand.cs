using Booking.Domain.Repositories;
using FluentValidation;
using MediatR;

namespace Booking.Application.Commands;

// ── Command ──────────────────────────────────────────────────────────────────
public record CreateBookingCommand(
    Guid EventId,
    Guid UserId,
    string SeatNumber,
    decimal TotalAmount,
    string Currency = "USD") : IRequest<Guid>;

// ── Validator ─────────────────────────────────────────────────────────────────
public class CreateBookingCommandValidator : AbstractValidator<CreateBookingCommand>
{
    public CreateBookingCommandValidator()
    {
        RuleFor(x => x.EventId).NotEmpty();
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.SeatNumber).NotEmpty().MaximumLength(20);
        RuleFor(x => x.TotalAmount).GreaterThan(0);
        RuleFor(x => x.Currency).NotEmpty().Length(3);
    }
}

// ── Handler ───────────────────────────────────────────────────────────────────
public class CreateBookingCommandHandler : IRequestHandler<CreateBookingCommand, Guid>
{
    private readonly IBookingRepository _repo;
    private readonly IUnitOfWork _uow;
    private readonly ISeatLockService _seatLock;

    public CreateBookingCommandHandler(
        IBookingRepository repo, IUnitOfWork uow, ISeatLockService seatLock)
    {
        _repo = repo;
        _uow = uow;
        _seatLock = seatLock;
    }

    public async Task<Guid> Handle(CreateBookingCommand cmd, CancellationToken ct)
    {
        // Lock seat in Redis for 10 minutes to prevent overselling
        var locked = await _seatLock.TryLockAsync(cmd.EventId, cmd.SeatNumber, TimeSpan.FromMinutes(10), ct);
        if (!locked)
            throw new InvalidOperationException($"Seat {cmd.SeatNumber} is currently held by another user.");

        var booking = Domain.Aggregates.Booking.Create(
            cmd.EventId, cmd.UserId, cmd.SeatNumber, cmd.TotalAmount, cmd.Currency);

        _repo.Add(booking);
        await _uow.SaveChangesAsync(ct);

        return booking.Id;
    }
}

// ── Ports (implemented in Infrastructure) ────────────────────────────────────
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}

public interface ISeatLockService
{
    Task<bool> TryLockAsync(Guid eventId, string seat, TimeSpan ttl, CancellationToken ct = default);
    Task ReleaseAsync(Guid eventId, string seat, CancellationToken ct = default);
}
