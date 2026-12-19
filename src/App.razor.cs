using Microsoft.JSInterop;

namespace CampusCab;

public partial class App
{
    private readonly RouteService Routes = new();
    private readonly BookingService bookings;
    private static string[] Stops => RouteService.Stops;
    private static Vehicle[] Cars => Vehicle.Fleet;
    private static DateTime Now => BookingService.IndiaNow;
    private IReadOnlyList<Trip> Trips => bookings.Trips;
    private Route Current => Routes.Get(a, b);
    private Trip? receipt;
    private DateTime when = Now.AddHours(1);
    private int a, b = 1, car, seats = 1;
    private bool later, history, stored = true;
    private string Timing { get => later ? "true" : "false"; set => later = value == "true"; }
    private string message = "Loading routes…";
    private string? confirmId;

    public App() => bookings = new BookingService(Routes);

    private int Price(int i) => FareCalculator.Quote(Cars[i], Current.Km);
    private static string Status(Trip t) => t.StatusAt(Now);

    protected override async Task OnInitializedAsync()
    {
        try { await Routes.LoadAsync(Http); }
        catch (Exception ex) when (ex is HttpRequestException or InvalidDataException
                                      or System.Text.Json.JsonException or TaskCanceledException)
        {
            message = "Routes could not load. Refresh the page to retry.";
            return;
        }
        try { bookings.Restore(await JS.InvokeAsync<string?>("myTrips")); }
        catch (Exception ex) when (ex is System.Text.Json.JsonException or JSException)
        {
            stored = false;
        }
        await Draw();
    }

    private async Task Draw()
    {
        message = "";
        await JS.InvokeVoidAsync("routeView", Current.Path, Stops[a], Stops[b]);
    }

    private Task FromChanged()
    {
        if (a == b) b = (a + 1) % Stops.Length;
        return Draw();
    }

    private Task ToChanged()
    {
        if (a == b) a = (b + 1) % Stops.Length;
        return Draw();
    }

    private Task Swap()
    {
        (a, b) = (b, a);
        return Draw();
    }

    private void Fit()
    {
        if (Cars[car].Max < seats)
            car = Array.FindIndex(Cars, c => c.Max >= seats);
    }

    private async Task Save() =>
        stored = await JS.InvokeAsync<bool>("storeTrips", bookings.Serialize());

    private async Task Book()
    {
        if (receipt != null) return;
        (receipt, message) = bookings.Book(a, b, car, seats, later ? when : null, Now);
        if (receipt != null) await Save();
    }

    private void BookTab()
    {
        history = false;
        receipt = null;
        message = "";
        confirmId = null;
        later = false;
    }

    private void ShowTrips()
    {
        history = true;
        confirmId = null;
        message = "";
    }

    private async Task Cancel(Trip t)
    {
        bookings.Cancel(t);
        confirmId = null;
        await Save();
    }

    private async Task Repeat(Trip t)
    {
        BookTab();
        (a, b, car, seats) = (t.A, t.B, t.Car, t.Seats);
        await Draw();
    }
}
