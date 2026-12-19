namespace CampusCab;

// Field names match the original campus-trips-v1 local storage format.
public record Trip(string Id, int A, int B, int Car, int Seats, DateTime When,
                   int Fare, int Duration, bool Cancelled = false)
{
    public bool Overlaps(DateTime start, int minutes) =>
        !Cancelled && When < start.AddMinutes(minutes) && start < When.AddMinutes(Duration);

    public string StatusAt(DateTime now) =>
        Cancelled ? "Cancelled" : When.AddMinutes(Duration) < now ? "Past" : "Booked";
}
