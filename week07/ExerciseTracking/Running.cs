public class Running : Activity
{
    private double _distance;

    public Running(string date, double lengthInMinutes, double distance) 
        : base(date, lengthInMinutes)
    {
        _distance = distance;
    }

    public override double GetDistance() => _distance;
    public override double GetSpeed() => (GetDistance() / LengthInMinutes) * 60;


    public override double GetPace() => LengthInMinutes / GetDistance();
    public override string GetSummary()
    {
        return $"{Date} Running ({LengthInMinutes} min) - Distance:{GetDistance():0.0} km, Speed: {GetSpeed():0.0} km/h, Pace: {GetPace():0.00} min/km";
    }
}
