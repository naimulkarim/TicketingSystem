using Booking.Application.Commands;
using Booking.Domain.Repositories;
using FluentAssertions;
using NSubstitute;

namespace Unit.Booking;

public class CreateBookingCommandHandlerTests
{
    private readonly IBookingRepository _repo = Substitute.For<IBookingRepository>();
    private readonly IUnitOfWork _uow = Substitute.For<IUnitOfWork>();
    private readonly ISeatLockService _seatLock = Substitute.For<ISeatLockService>();

    private CreateBookingCommandHandler CreateHandler() =>
        new(_repo, _uow, _seatLock);

    [Fact]
    public async Task Handle_WhenSeatAvailable_ShouldAddBookingAndReturnId()
    {
        _seatLock.TryLockAsync(Arg.Any<Guid>(), Arg.Any<string>(),
            Arg.Any<TimeSpan>(), Arg.Any<CancellationToken>())
            .Returns(true);

        var cmd = new CreateBookingCommand(Guid.NewGuid(), Guid.NewGuid(), "B5", 50m);
        var handler = CreateHandler();

        var id = await handler.Handle(cmd, CancellationToken.None);

        id.Should().NotBeEmpty();
        _repo.Received(1).Add(Arg.Any<global::Booking.Domain.Aggregates.Booking>());
        await _uow.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WhenSeatLocked_ShouldThrowInvalidOperation()
    {
        _seatLock.TryLockAsync(Arg.Any<Guid>(), Arg.Any<string>(),
            Arg.Any<TimeSpan>(), Arg.Any<CancellationToken>())
            .Returns(false);

        var cmd = new CreateBookingCommand(Guid.NewGuid(), Guid.NewGuid(), "C3", 75m);
        var handler = CreateHandler();

        var act = async () => await handler.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*held by another user*");

        _repo.DidNotReceive().Add(Arg.Any<global::Booking.Domain.Aggregates.Booking>());
    }
}
