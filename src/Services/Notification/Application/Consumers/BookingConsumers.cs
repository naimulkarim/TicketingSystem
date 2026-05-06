using Booking.Domain.Events;
using MassTransit;

namespace Notification.Application.Consumers;

public class BookingConfirmedConsumer : IConsumer<BookingConfirmedIntegrationEvent>
{
    private readonly IEmailService _email;
    private readonly ILogger<BookingConfirmedConsumer> _logger;

    public BookingConfirmedConsumer(IEmailService email, ILogger<BookingConfirmedConsumer> logger)
    {
        _email = email;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<BookingConfirmedIntegrationEvent> ctx)
    {
        var msg = ctx.Message;
        _logger.LogInformation("Sending confirmation for booking {BookingId}", msg.BookingId);

        await _email.SendAsync(
            to: $"user-{msg.UserId}@example.com",
            subject: "Your ticket is confirmed!",
            body: $"Booking {msg.BookingId} confirmed. Payment ref: {msg.PaymentReference}");
    }
}

public class BookingCancelledConsumer : IConsumer<BookingCancelledIntegrationEvent>
{
    private readonly IEmailService _email;

    public BookingCancelledConsumer(IEmailService email) => _email = email;

    public async Task Consume(ConsumeContext<BookingCancelledIntegrationEvent> ctx)
    {
        var msg = ctx.Message;
        await _email.SendAsync(
            to: $"user-{msg.BookingId}@example.com",
            subject: "Booking cancelled",
            body: $"Your booking {msg.BookingId} was cancelled. Reason: {msg.Reason}");
    }
}

public interface IEmailService
{
    Task SendAsync(string to, string subject, string body);
}
