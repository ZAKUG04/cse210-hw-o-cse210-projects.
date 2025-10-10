using System;

public class SimpleGoal : Goal
{
    private bool _isComplete;

    public SimpleGoal(string shortName, string description, int points)
        : base(shortName, description, points)
    {
        _isComplete = false;
    }
    public override int RecordEvent()
    {
        if (!_isComplete)
        {
            _isComplete = true;
            return _points;
        }
        else
        {
            return 0;
        }
    }

    public override bool IsComplete()
    {
        return _isComplete;
    }

    public override string GetDetailsString()
    {
        string mark = _isComplete ? "[X]" : "[ ]";
        return $"{mark} {_shortName} ({_description})";
    }
    public override string GetStringRepresentation()
    {
        return $"Simple:{_shortName}|{_description}|{_points}|{_isComplete}";
    }
}
