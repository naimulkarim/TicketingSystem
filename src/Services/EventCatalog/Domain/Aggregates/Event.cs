using SharedKernel.Domain;

namespace EventCatalog.Domain.Aggregates;

public class Event : AggregateRoot<Guid>
{
    public string Title { get; private set; } = null!;
    public string Description { get; private set; } = null!;
    public string Category { get; private set; } = null!;   // Concert, Sports, Theater
    public string Venue { get; private set; } = null!;
    public string City { get; private set; } = null!;
    public DateTime StartsAtUtc { get; private set; }
    public decimal BasePrice { get; private set; }
    public string Currency { get; private set; } = null!;
    public int TotalSeats { get; private set; }
    public int AvailableSeats { get; private set; }
    public bool IsPublished { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    private readonly List<SeatMap> _seats = new();
    public IReadOnlyList<SeatMap> Seats => _seats.AsReadOnly();

    private Event() { } // EF Core

    public static Event Create(string title, string description, string category,
        string venue, string city, DateTime startsAt, decimal basePrice,
        string currency, int totalSeats)
    {
        var ev = new Event
        {
            Id = Guid.NewGuid(),
            Title = title,
            Description = description,
            Category = category,
            Venue = venue,
            City = city,
            StartsAtUtc = startsAt,
            BasePrice = basePrice,
            Currency = currency,
            TotalSeats = totalSeats,
            AvailableSeats = totalSeats,
            IsPublished = false,
            CreatedAtUtc = DateTime.UtcNow
        };

        ev.RaiseDomainEvent(new EventCreatedDomainEvent(ev.Id, title, startsAt));
        return ev;
    }

    public void Publish()
    {
        IsPublished = true;
        RaiseDomainEvent(new EventPublishedDomainEvent(Id, Title));
    }

    public void ReserveSeat(string seatNumber)
    {
        if (AvailableSeats <= 0)
            throw new InvalidOperationException("No seats available");
        AvailableSeats--;
    }

    public void ReleaseSeat(string seatNumber)
    {
        AvailableSeats++;
    }
}

public class SeatMap : Entity<Guid>
{
    public Guid EventId { get; private set; }
    public string SeatNumber { get; private set; } = null!;
    public string Section { get; private set; } = null!;
    public string Row { get; private set; } = null!;
    public bool IsReserved { get; private set; }
    public decimal Price { get; private set; }

    private SeatMap() { }
}

public record EventCreatedDomainEvent(Guid EventId, string Title, DateTime StartsAt) : DomainEvent;
public record EventPublishedDomainEvent(Guid EventId, string Title) : DomainEvent;
