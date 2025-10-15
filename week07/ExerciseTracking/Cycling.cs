public class Cycling : Activity
{
    private double _speed;

    public Cycling(string date, double lengthInMinutes, double speed) 
        : base(date, lengthInMinutes)
    {
        _speed = speed;
    }

    public override double GetDistance() => (_speed * LengthInMinutes) / 60;
    public override double GetSpeed() => _speed;
    public override double GetPace() => 60 / _speed;

    public override string GetSummary()
    {
        return $"{Date} Cycling ({LengthInMinutes} min) - Distance: {GetDistance():0.0} km, Speed: {GetSpeed():0.0} km/h, Pace:{GetPace():0.00} min/km";
    }
}
