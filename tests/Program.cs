using CampusCab;

static void Check(bool condition, string name)
{
    if (!condition) throw new Exception(name);
    Console.WriteLine($"PASS: {name}");
}

var routes = new RouteService();
using var client = new HttpClient(new RouteFixture()) { BaseAddress = new Uri("https://example.invalid/") };
await routes.LoadAsync(client);
Check(routes.IsReady, "All 30 directed routes load");
var service = new BookingService(routes);
var now = new DateTime(2026, 12, 19, 10, 0, 0);
var start = now.AddHours(2);
Check(FareCalculator.Quote(Vehicle.Fleet[0], 10.5m) == 151, "Half rupees round up");
Check(service.Book(0, 1, 0, 4, null, now).Ride == null, "Capacity check");
Check(service.Book(0, 1, 1, 1, now, now).Ride == null, "Scheduled pickup must be future");
Check(service.Book(0, 1, 1, 1, now.AddDays(31), now).Ride == null, "30-day limit");
var trip = service.Book(0, 1, 0, 1, start, now).Ride!;
Check(trip.Fare == 236 && trip.Duration == 24, "Campus to station quote");
Check(service.Book(0, 1, 0, 1, start.AddMinutes(-1), now).Ride == null, "Overlap rejected");
Check(service.Book(0, 1, 0, 1, start.AddMinutes(24), now).Ride != null, "Adjacent slots allowed");
service.Cancel(trip);
Check(service.Book(0, 1, 0, 1, start, now).Ride != null, "Rebook after cancellation");
var copy = new BookingService(routes);
copy.Restore(service.Serialize());
Check(copy.Trips.SequenceEqual(service.Trips), "History survives reload");
Check(copy.Trips.Last().StatusAt(start) == "Cancelled", "Cancellation survives reload");
Check(copy.Trips.First().StatusAt(start.AddHours(1)) == "Past", "Completed trip status");

sealed class RouteFixture : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
    {
        var file = Path.Combine(AppContext.BaseDirectory, "routes.json");
        return Task.FromResult(new HttpResponseMessage { Content = new StringContent(File.ReadAllText(file)) });
    }
}
