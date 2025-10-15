public class Swimming : Activity
{
    private int _laps;

    public Swimming(string date, double lengthInMinutes, int laps) 
        : base(date, lengthInMinutes)
    {
        _laps = laps;
    }

    public override double GetDistance() => (_laps * 50.0) / 1000; // km
    public override double GetSpeed() => (GetDistance() / LengthInMinutes) * 60;
    public override double GetPace() => LengthInMinutes / GetDistance();

    public override string GetSummary()
    {
        return $"{Date} Swimming ({LengthInMinutes} min) - Distance:{GetDistance():0.00} km, Speed: {GetSpeed():0.0} km/h, Pace: {GetPace():0.00} min/km";
    }
}
