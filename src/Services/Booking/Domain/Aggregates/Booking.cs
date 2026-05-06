using SharedKernel.Domain;

namespace Booking.Domain.Aggregates;

public enum BookingStatus { Pending, Confirmed, Cancelled, Refunded }

public class Booking : AggregateRoot<Guid>
{
    public Guid EventId { get; private set; }
    public Guid UserId { get; private set; }
    public string SeatNumber { get; private set; } = null!;
    public decimal TotalAmount { get; private set; }
    public string Currency { get; private set; } = null!;
    public BookingStatus Status { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? ConfirmedAtUtc { get; private set; }
    public string? PaymentReference { get; private set; }

    private Booking() { } // EF Core

    public static Booking Create(Guid eventId, Guid userId, string seatNumber,
        decimal totalAmount, string currency = "USD")
    {
        var booking = new Booking
        {
            Id = Guid.NewGuid(),
            EventId = eventId,
            UserId = userId,
            SeatNumber = seatNumber,
            TotalAmount = totalAmount,
            Currency = currency,
            Status = BookingStatus.Pending,
            CreatedAtUtc = DateTime.UtcNow
        };

        booking.RaiseDomainEvent(new BookingCreatedEvent(
            booking.Id, eventId, userId, seatNumber, totalAmount, currency));

        return booking;
    }

    public void Confirm(string paymentReference)
    {
        if (Status != BookingStatus.Pending)
            throw new InvalidOperationException($"Cannot confirm booking in status {Status}");

        Status = BookingStatus.Confirmed;
        PaymentReference = paymentReference;
        ConfirmedAtUtc = DateTime.UtcNow;

        RaiseDomainEvent(new BookingConfirmedEvent(Id, EventId, UserId, paymentReference));
    }

    public void Cancel(string reason)
    {
        if (Status == BookingStatus.Cancelled)
            throw new InvalidOperationException("Booking already cancelled");

        Status = BookingStatus.Cancelled;
        RaiseDomainEvent(new BookingCancelledEvent(Id, EventId, UserId, SeatNumber, reason));
    }
}
