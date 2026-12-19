using System.Text.Json;

namespace CampusCab;

public sealed class BookingService(RouteService routes)
{
    private List<Trip> trips = new();
    public IReadOnlyList<Trip> Trips => trips;

    // Pickup fields and saved trips are local wall-clock times in India.
    public static DateTime IndiaNow =>
        DateTime.SpecifyKind(DateTime.UtcNow.AddMinutes(330), DateTimeKind.Unspecified);

    public string Serialize() => JsonSerializer.Serialize(trips);

    public void Restore(string? json)
    {
        var saved = JsonSerializer.Deserialize<List<Trip?>>(json ?? "[]") ?? [];
        trips = saved.OfType<Trip>().Where(t =>
            t.A >= 0 && t.A < RouteService.Stops.Length &&
            t.B >= 0 && t.B < RouteService.Stops.Length && t.A != t.B &&
            t.Car >= 0 && t.Car < Vehicle.Fleet.Length &&
            t.Seats > 0 && t.Seats <= Vehicle.Fleet[t.Car].Max &&
            t.Duration is > 0 and <= 1440 && t.When < DateTime.MaxValue.AddDays(-1)
        ).ToList();
    }

    public (Trip? Ride, string Error) Book(int pickup, int destination, int car,
                                         int seats, DateTime? scheduled, DateTime now)
    {
        if (scheduled.HasValue && (scheduled.Value <= now || scheduled.Value > now.AddDays(30)))
            return (null, "Choose a future pickup within 30 days.");
        if (car < 0 || car >= Vehicle.Fleet.Length || seats < 1 || seats > Vehicle.Fleet[car].Max)
            return (null, "Choose a cab with enough seats.");

        var start = scheduled ?? now;
        var route = routes.Get(pickup, destination);
        if (trips.Any(t => t.Overlaps(start, route.Minutes)))
            return (null, "You already have a trip at that time. Change the time or cancel it in My trips.");

        var fare = FareCalculator.Quote(Vehicle.Fleet[car], route.Km);
        var id = "CC" + Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
        var ride = new Trip(id, pickup, destination, car, seats, start, fare, route.Minutes);
        trips.Insert(0, ride);
        return (ride, "");
    }

    public void Cancel(Trip trip)
    {
        int index = trips.IndexOf(trip);
        if (index >= 0) trips[index] = trip with { Cancelled = true };
    }
}
