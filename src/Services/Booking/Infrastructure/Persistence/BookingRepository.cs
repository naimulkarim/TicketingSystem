using Booking.Application.Commands;
using Booking.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Booking.Infrastructure.Persistence;

public class BookingRepository : IBookingRepository
{
    private readonly BookingDbContext _ctx;
    public BookingRepository(BookingDbContext ctx) => _ctx = ctx;

    public async Task<Domain.Aggregates.Booking?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await _ctx.Bookings.FirstOrDefaultAsync(b => b.Id == id, ct);

    public async Task<List<Domain.Aggregates.Booking>> GetByUserIdAsync(Guid userId, CancellationToken ct = default) =>
        await _ctx.Bookings.Where(b => b.UserId == userId).ToListAsync(ct);

    public void Add(Domain.Aggregates.Booking booking) => _ctx.Bookings.Add(booking);
    public void Update(Domain.Aggregates.Booking booking) => _ctx.Bookings.Update(booking);
}

public class UnitOfWork : IUnitOfWork
{
    private readonly BookingDbContext _ctx;
    public UnitOfWork(BookingDbContext ctx) => _ctx = ctx;
    public async Task<int> SaveChangesAsync(CancellationToken ct = default) =>
        await _ctx.SaveChangesAsync(ct);
}
