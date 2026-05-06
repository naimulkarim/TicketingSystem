using Booking.Domain.Events;
using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace Payment.Infrastructure.Messaging;

public class ProcessPaymentConsumer : IConsumer<ProcessPaymentCommand>
{
    private readonly PaymentDbContext _ctx;
    private readonly IStripeService _stripe;

    public ProcessPaymentConsumer(PaymentDbContext ctx, IStripeService stripe)
    {
        _ctx = ctx;
        _stripe = stripe;
    }

    public async Task Consume(ConsumeContext<ProcessPaymentCommand> context)
    {
        var cmd = context.Message;
        var payment = Domain.Aggregates.Payment.Create(
            cmd.BookingId, cmd.UserId, cmd.Amount, cmd.Currency);
        _ctx.Payments.Add(payment);

        try
        {
            var pspRef = await _stripe.ChargeAsync(cmd.Amount, cmd.Currency);
            payment.Succeed(pspRef);
        }
        catch (Exception ex)
        {
            payment.Fail(ex.Message);
        }

        await _ctx.SaveChangesAsync(context.CancellationToken);

        // Publish result back to saga
        await context.Publish(new PaymentProcessedEvent(
            cmd.BookingId,
            payment.Status == Domain.Aggregates.PaymentStatus.Succeeded,
            payment.PspReference,
            payment.FailureReason));
    }
}

public interface IStripeService
{
    Task<string> ChargeAsync(decimal amount, string currency);
}
