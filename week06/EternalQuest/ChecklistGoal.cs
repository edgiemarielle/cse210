using System;

public class ChecklistGoal : Goal
{
    private int _amountCompleted;
    private int _target;
    private int _bonus;

    public ChecklistGoal(string name, string description, string points, string target, string bonus) : base(name, description, points)
    {
        _amountCompleted = 0;
        _target = int.Parse(target);
        _bonus = int.Parse(bonus);
    }

    public override void RecordEvent()
    {
        _amountCompleted++;
    }

    public override int GetBonus()
    {
        return _bonus;
    }

    public override bool IsComplete()
    {
        return _amountCompleted >= _target;
    }

    public override string GetDetailsString()
    {
        string checkbox = IsComplete() ? "[X]" : "[ ]";
        return $"{checkbox} {_shortName} {_description} {_amountCompleted}/{_target} times";
    }

    public override string GetStringRepresentation()
    {
        return $"Checklist Goal: {_shortName} | {_description} | {_points} | {_amountCompleted} | {_target} | {_bonus}";
    }
}