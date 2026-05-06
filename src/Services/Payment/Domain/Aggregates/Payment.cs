// ── Payment Aggregate ─────────────────────────────────────────────────────────
using SharedKernel.Domain;

namespace Payment.Domain.Aggregates;

public enum PaymentStatus { Pending, Succeeded, Failed, Refunded }

public class Payment : AggregateRoot<Guid>
{
    public Guid BookingId { get; private set; }
    public Guid UserId { get; private set; }
    public decimal Amount { get; private set; }
    public string Currency { get; private set; } = null!;
    public PaymentStatus Status { get; private set; }
    public string? PspReference { get; private set; }
    public string? FailureReason { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    private Payment() { }

    public static Payment Create(Guid bookingId, Guid userId, decimal amount, string currency)
    {
        var p = new Payment
        {
            Id = Guid.NewGuid(), BookingId = bookingId, UserId = userId,
            Amount = amount, Currency = currency,
            Status = PaymentStatus.Pending, CreatedAtUtc = DateTime.UtcNow
        };
        p.RaiseDomainEvent(new PaymentInitiatedEvent(p.Id, bookingId, amount));
        return p;
    }

    public void Succeed(string pspReference)
    {
        Status = PaymentStatus.Succeeded;
        PspReference = pspReference;
        RaiseDomainEvent(new PaymentSucceededEvent(Id, BookingId, pspReference));
    }

    public void Fail(string reason)
    {
        Status = PaymentStatus.Failed;
        FailureReason = reason;
        RaiseDomainEvent(new PaymentFailedEvent(Id, BookingId, reason));
    }
}

public record PaymentInitiatedEvent(Guid PaymentId, Guid BookingId, decimal Amount) : DomainEvent;
public record PaymentSucceededEvent(Guid PaymentId, Guid BookingId, string PspReference) : DomainEvent;
public record PaymentFailedEvent(Guid PaymentId, Guid BookingId, string Reason) : DomainEvent;
