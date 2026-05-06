namespace Booking.Domain.Repositories;

public interface IBookingRepository
{
    Task<Aggregates.Booking?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<List<Aggregates.Booking>> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    void Add(Aggregates.Booking booking);
    void Update(Aggregates.Booking booking);
}
