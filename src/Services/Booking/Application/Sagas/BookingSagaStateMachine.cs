using Booking.Domain.Events;
using MassTransit;

namespace Booking.Application.Sagas;

// ── Saga State ────────────────────────────────────────────────────────────────
public class BookingSagaState : SagaStateMachineInstance
{
    public Guid CorrelationId { get; set; }   // = BookingId
    public string CurrentState { get; set; } = null!;
    public Guid EventId { get; set; }
    public Guid UserId { get; set; }
    public string SeatNumber { get; set; } = null!;
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; } = null!;
    public string? PaymentReference { get; set; }
    public string? FailureReason { get; set; }
    public DateTime CreatedAt { get; set; }
}

// ── Saga State Machine ────────────────────────────────────────────────────────
public class BookingSagaStateMachine : MassTransitStateMachine<BookingSagaState>
{
    public State AwaitingPayment { get; private set; } = null!;
    public State PaymentProcessed { get; private set; } = null!;
    public State Completed { get; private set; } = null!;
    public State Failed { get; private set; } = null!;

    public Event<BookingCreatedIntegrationEvent> BookingCreated { get; private set; } = null!;
    public Event<PaymentProcessedEvent> PaymentCompleted { get; private set; } = null!;

    public BookingSagaStateMachine()
    {
        InstanceState(x => x.CurrentState);

        Event(() => BookingCreated,
            x => x.CorrelateById(ctx => ctx.Message.BookingId));

        Event(() => PaymentCompleted,
            x => x.CorrelateById(ctx => ctx.Message.BookingId));

        Initially(
            When(BookingCreated)
                .Then(ctx =>
                {
                    ctx.Saga.EventId = ctx.Message.EventId;
                    ctx.Saga.UserId = ctx.Message.UserId;
                    ctx.Saga.SeatNumber = ctx.Message.SeatNumber;
                    ctx.Saga.TotalAmount = ctx.Message.TotalAmount;
                    ctx.Saga.Currency = ctx.Message.Currency;
                    ctx.Saga.CreatedAt = DateTime.UtcNow;
                })
                .Publish(ctx => new ProcessPaymentCommand(
                    ctx.Saga.CorrelationId,
                    ctx.Saga.UserId,
                    ctx.Saga.TotalAmount,
                    ctx.Saga.Currency))
                .TransitionTo(AwaitingPayment));

        During(AwaitingPayment,
            When(PaymentCompleted, ctx => ctx.Message.Success)
                .Then(ctx => ctx.Saga.PaymentReference = ctx.Message.PaymentReference)
                .Publish(ctx => new IssueTicketCommand(
                    ctx.Saga.CorrelationId,
                    ctx.Saga.EventId,
                    ctx.Saga.UserId,
                    ctx.Saga.SeatNumber))
                .Publish(ctx => new BookingConfirmedIntegrationEvent(
                    ctx.Saga.CorrelationId,
                    ctx.Saga.UserId,
                    ctx.Saga.PaymentReference!))
                .TransitionTo(Completed)
                .Finalize(),

            When(PaymentCompleted, ctx => !ctx.Message.Success)
                .Then(ctx => ctx.Saga.FailureReason = ctx.Message.FailureReason)
                .Publish(ctx => new ReleaseSeatsCommand(ctx.Saga.EventId, ctx.Saga.SeatNumber))
                .Publish(ctx => new BookingCancelledIntegrationEvent(
                    ctx.Saga.CorrelationId,
                    ctx.Saga.EventId,
                    ctx.Saga.SeatNumber,
                    ctx.Saga.FailureReason ?? "Payment failed"))
                .TransitionTo(Failed)
                .Finalize());

        SetCompletedWhenFinalized();
    }
}
