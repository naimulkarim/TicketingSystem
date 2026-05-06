using SharedKernel.Domain;

namespace Booking.Domain.Aggregates;

public record BookingCreatedEvent(
    Guid BookingId,
    Guid EventId,
    Guid UserId,
    string SeatNumber,
    decimal TotalAmount,
    string Currency) : DomainEvent;

public record BookingConfirmedEvent(
    Guid BookingId,
    Guid EventId,
    Guid UserId,
    string PaymentReference) : DomainEvent;

public record BookingCancelledEvent(
    Guid BookingId,
    Guid EventId,
    Guid UserId,
    string SeatNumber,
    string Reason) : DomainEvent;

// Integration events published to RabbitMQ (cross-service contracts)
public record BookingCreatedIntegrationEvent(
    Guid BookingId, Guid EventId, Guid UserId,
    string SeatNumber, decimal TotalAmount, string Currency);

public record BookingConfirmedIntegrationEvent(
    Guid BookingId, Guid UserId, string PaymentReference);

public record BookingCancelledIntegrationEvent(
    Guid BookingId, Guid EventId, string SeatNumber, string Reason);

public record ReleaseSeatsCommand(Guid EventId, string SeatNumber);
public record ProcessPaymentCommand(Guid BookingId, Guid UserId, decimal Amount, string Currency);
public record PaymentProcessedEvent(Guid BookingId, bool Success, string? PaymentReference, string? FailureReason);
public record IssueTicketCommand(Guid BookingId, Guid EventId, Guid UserId, string SeatNumber);
