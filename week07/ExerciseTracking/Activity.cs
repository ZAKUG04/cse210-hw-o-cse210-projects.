using System;

public abstract class Activity
{
    private string _date;
    private double _lengthInMinutes;

    public Activity(string date, double lengthInMinutes)
    {
        _date = date;
        _lengthInMinutes = lengthInMinutes;
    }

    public string Date { get => _date; set => _date = value; }
    public double LengthInMinutes { get => _lengthInMinutes; set => _lengthInMinutes = value; }
    public abstract double GetDistance();
    public abstract double GetSpeed();
    public abstract double GetPace();
    public virtual string GetSummary()
    {
        return $"{Date} ({LengthInMinutes} min) - Distance: {GetDistance():0.0}, Speed: {GetSpeed():0.0}, Pace:{GetPace():0.00}";
    }
}
