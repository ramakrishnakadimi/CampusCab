using System.Net.Http.Json;

namespace CampusCab;

public record Route(decimal Km, int Minutes, double[][] Path);

public sealed class RouteService
{
    public static readonly string[] Stops =
    [
        "LPU campus", "Jalandhar City Station", "Phagwara Junction",
        "Jalandhar Bus Stand", "Jalandhar Cantt", "Model Town"
    ];

    private Dictionary<string, Route> routes = new();
    public bool IsReady => routes.Count > 0;
    public Route Get(int pickup, int destination) => routes[$"{pickup}-{destination}"];

    public async Task LoadAsync(HttpClient http)
    {
        var data = await http.GetFromJsonAsync<Dictionary<string, Route>>("routes.json")
            ?? throw new InvalidDataException("Missing route data.");

        // One direction can have a different fare and travel time from the reverse.
        for (int from = 0; from < Stops.Length; from++)
        for (int to = 0; to < Stops.Length; to++)
        {
            if (from == to) continue;
            if (!data.TryGetValue($"{from}-{to}", out var route) ||
                route is null || route.Km <= 0 || route.Minutes <= 0 ||
                route.Path is not { Length: >= 2 } ||
                route.Path.Any(point => point is not { Length: 2 }))
                throw new InvalidDataException($"Invalid route from {from} to {to}.");
        }
        routes = data;
    }
}
