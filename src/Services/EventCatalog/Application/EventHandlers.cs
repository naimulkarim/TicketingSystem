using EventCatalog.Domain.Aggregates;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EventCatalog.Application;

// ── DTOs ──────────────────────────────────────────────────────────────────────
public record EventDto(Guid Id, string Title, string Description, string Category,
    string Venue, string City, DateTime StartsAtUtc, decimal BasePrice,
    string Currency, int TotalSeats, int AvailableSeats, bool IsPublished);

// ── Commands ──────────────────────────────────────────────────────────────────
public record CreateEventCommand(string Title, string Description, string Category,
    string Venue, string City, DateTime StartsAtUtc, decimal BasePrice,
    string Currency, int TotalSeats) : IRequest<Guid>;

public record PublishEventCommand(Guid EventId) : IRequest;

public class CreateEventValidator : AbstractValidator<CreateEventCommand>
{
    public CreateEventValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Category).NotEmpty();
        RuleFor(x => x.StartsAtUtc).GreaterThan(DateTime.UtcNow);
        RuleFor(x => x.BasePrice).GreaterThanOrEqualTo(0);
        RuleFor(x => x.TotalSeats).GreaterThan(0);
    }
}

public class CreateEventHandler : IRequestHandler<CreateEventCommand, Guid>
{
    private readonly EventCatalogDbContext _ctx;
    public CreateEventHandler(EventCatalogDbContext ctx) => _ctx = ctx;

    public async Task<Guid> Handle(CreateEventCommand cmd, CancellationToken ct)
    {
        var ev = Event.Create(cmd.Title, cmd.Description, cmd.Category,
            cmd.Venue, cmd.City, cmd.StartsAtUtc, cmd.BasePrice, cmd.Currency, cmd.TotalSeats);
        _ctx.Events.Add(ev);
        await _ctx.SaveChangesAsync(ct);
        return ev.Id;
    }
}

// ── Queries ───────────────────────────────────────────────────────────────────
public record GetEventByIdQuery(Guid Id) : IRequest<EventDto?>;
public record SearchEventsQuery(string? City, string? Category, DateTime? From, int Page = 1, int PageSize = 20)
    : IRequest<List<EventDto>>;

public class GetEventByIdHandler : IRequestHandler<GetEventByIdQuery, EventDto?>
{
    private readonly EventCatalogDbContext _ctx;
    public GetEventByIdHandler(EventCatalogDbContext ctx) => _ctx = ctx;

    public async Task<EventDto?> Handle(GetEventByIdQuery q, CancellationToken ct)
    {
        var ev = await _ctx.Events.AsNoTracking().FirstOrDefaultAsync(e => e.Id == q.Id, ct);
        return ev is null ? null : Map(ev);
    }

    private static EventDto Map(Event e) => new(e.Id, e.Title, e.Description, e.Category,
        e.Venue, e.City, e.StartsAtUtc, e.BasePrice, e.Currency,
        e.TotalSeats, e.AvailableSeats, e.IsPublished);
}

public class SearchEventsHandler : IRequestHandler<SearchEventsQuery, List<EventDto>>
{
    private readonly EventCatalogDbContext _ctx;
    public SearchEventsHandler(EventCatalogDbContext ctx) => _ctx = ctx;

    public async Task<List<EventDto>> Handle(SearchEventsQuery q, CancellationToken ct)
    {
        var query = _ctx.Events.AsNoTracking().Where(e => e.IsPublished);
        if (!string.IsNullOrEmpty(q.City)) query = query.Where(e => e.City == q.City);
        if (!string.IsNullOrEmpty(q.Category)) query = query.Where(e => e.Category == q.Category);
        if (q.From.HasValue) query = query.Where(e => e.StartsAtUtc >= q.From);

        return await query
            .OrderBy(e => e.StartsAtUtc)
            .Skip((q.Page - 1) * q.PageSize)
            .Take(q.PageSize)
            .Select(e => new EventDto(e.Id, e.Title, e.Description, e.Category,
                e.Venue, e.City, e.StartsAtUtc, e.BasePrice, e.Currency,
                e.TotalSeats, e.AvailableSeats, e.IsPublished))
            .ToListAsync(ct);
    }
}
