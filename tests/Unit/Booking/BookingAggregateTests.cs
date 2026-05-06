using Booking.Domain.Aggregates;
using FluentAssertions;

namespace Unit.Booking;

public class BookingAggregateTests
{
    // ── Create ────────────────────────────────────────────────────────────────

    [Fact]
    public void Create_ShouldSetPendingStatus()
    {
        var booking = MakeBooking();
        booking.Status.Should().Be(BookingStatus.Pending);
    }

    [Fact]
    public void Create_ShouldRaiseBookingCreatedEvent()
    {
        var booking = MakeBooking();
        booking.DomainEvents.Should().ContainSingle()
            .Which.Should().BeOfType<BookingCreatedEvent>();
    }

    [Fact]
    public void Create_ShouldAssignNewId()
    {
        var booking = MakeBooking();
        booking.Id.Should().NotBeEmpty();
    }

    // ── Confirm ───────────────────────────────────────────────────────────────

    [Fact]
    public void Confirm_WhenPending_ShouldSetConfirmedStatus()
    {
        var booking = MakeBooking();
        booking.Confirm("pi_123");
        booking.Status.Should().Be(BookingStatus.Confirmed);
    }

    [Fact]
    public void Confirm_WhenPending_ShouldSetPaymentReference()
    {
        var booking = MakeBooking();
        booking.Confirm("pi_abc");
        booking.PaymentReference.Should().Be("pi_abc");
    }

    [Fact]
    public void Confirm_WhenPending_ShouldRaiseBookingConfirmedEvent()
    {
        var booking = MakeBooking();
        booking.Confirm("pi_123");
        booking.DomainEvents.Should().Contain(e => e is BookingConfirmedEvent);
    }

    [Fact]
    public void Confirm_WhenAlreadyConfirmed_ShouldThrow()
    {
        var booking = MakeBooking();
        booking.Confirm("pi_123");
        var act = () => booking.Confirm("pi_456");
        act.Should().Throw<InvalidOperationException>();
    }

    // ── Cancel ────────────────────────────────────────────────────────────────

    [Fact]
    public void Cancel_WhenPending_ShouldSetCancelledStatus()
    {
        var booking = MakeBooking();
        booking.Cancel("User requested");
        booking.Status.Should().Be(BookingStatus.Cancelled);
    }

    [Fact]
    public void Cancel_WhenPending_ShouldRaiseBookingCancelledEvent()
    {
        var booking = MakeBooking();
        booking.Cancel("Payment failed");
        booking.DomainEvents.Should().Contain(e => e is BookingCancelledEvent);
    }

    [Fact]
    public void Cancel_WhenAlreadyCancelled_ShouldThrow()
    {
        var booking = MakeBooking();
        booking.Cancel("first");
        var act = () => booking.Cancel("second");
        act.Should().Throw<InvalidOperationException>();
    }

    // ── Domain Events ─────────────────────────────────────────────────────────

    [Fact]
    public void ClearDomainEvents_ShouldRemoveAllEvents()
    {
        var booking = MakeBooking();
        booking.Confirm("pi_x");
        booking.ClearDomainEvents();
        booking.DomainEvents.Should().BeEmpty();
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    private static global::Booking.Domain.Aggregates.Booking MakeBooking() =>
        global::Booking.Domain.Aggregates.Booking.Create(
            Guid.NewGuid(), Guid.NewGuid(), "A1", 99.99m, "USD");
}
