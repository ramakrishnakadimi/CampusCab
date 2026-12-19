namespace CampusCab;

public record Vehicle(string Name, int Max, int Base, int Rate, string Color, string Detail)
{
    // Keep the order stable. Older browser bookings refer to cars by index.
    public static readonly Vehicle[] Fleet =
    [
        new("Mini", 3, 35, 11, "#ffd166", "Budget ride"),
        new("Sedan", 4, 55, 14, "#d6d9f8", "Extra comfort"),
        new("XL", 6, 80, 18, "#8acdc6", "Group ride")
    ];
}
