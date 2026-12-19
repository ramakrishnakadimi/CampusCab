namespace CampusCab;

public static class FareCalculator
{
    public static int Quote(Vehicle vehicle, decimal kilometres)
    {
        if (kilometres <= 0)
            throw new ArgumentOutOfRangeException(nameof(kilometres));

        decimal total = vehicle.Base + vehicle.Rate * kilometres;
        return (int)Math.Round(total, MidpointRounding.AwayFromZero);
    }
}
