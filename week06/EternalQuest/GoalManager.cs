
using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    public void AddGoal(Goal goal)
    {
        _goals.Add(goal);
    }

    public void DisplayGoals()
    {
        Console.WriteLine("\nYour Goals:");

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void DisplayScore()
    {
        Console.WriteLine($"\nYour current score: {_score}");
    }

    public void RecordEvent(int index)
    {
        if (index < 0 || index >= _goals.Count)
        {
            Console.WriteLine("Invalid goal number.");
            return;
        }

        Goal goal = _goals[index];

        if (goal.IsComplete())
        {
            Console.WriteLine("This goal is already completed.");
            return;
        }

        goal.RecordEvent();

        int earnedPoints = goal.GetPoints();

        _score += earnedPoints;

        if (goal is ChecklistGoal checklist && checklist.IsComplete())
        {
            _score += checklist.GetBonus();

            earnedPoints += checklist.GetBonus();

            Console.WriteLine($"Bonus earned: {checklist.GetBonus()} points!");
        }

        Console.WriteLine($"You earned {earnedPoints} points!");
    }

    public void SaveGoals(string filename)
    {
        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            outputFile.WriteLine(_score);

            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GetStringRepresentation());
            }
        }

        Console.WriteLine("Goals saved successfully!");
    }

    public void LoadGoals(string filename)
    {
        if (!File.Exists(filename))
        {
            Console.WriteLine("Save file not found.");
            return;
        }

        string[] lines = File.ReadAllLines(filename);

        if (lines.Length == 0 || !int.TryParse(lines[0], out int loadedScore))
        {
            Console.WriteLine("Invalid save file.");
            return;
        }

        List<Goal> loadedGoals = new List<Goal>();

        try
        {
            for (int i = 1; i < lines.Length; i++)
            {
                string[] data = lines[i].Split('|');

                Goal goal = CreateGoalFromData(data);

                if (goal == null)
                {
                    throw new FormatException();
                }

                loadedGoals.Add(goal);
            }

            _goals = loadedGoals;
            _score = loadedScore;

            Console.WriteLine("Goals loaded successfully!");
        }
        catch (Exception)
        {
            Console.WriteLine("The save file contains invalid data.");
        }
    }

    private Goal CreateGoalFromData(string[] data)
    {
        string type = data[0];

        string name = data[1];
        string description = data[2];
        int points = int.Parse(data[3]);

        switch (type)
        {
            case "SimpleGoal":
                if (data.Length != 5)
                    return null;

                SimpleGoal simple = new SimpleGoal(name, description, points);

                if (bool.Parse(data[4]))
                {
                    simple.RecordEvent();
                }

                return simple;

            case "EternalGoal":
                if (data.Length != 4)
                    return null;

                return new EternalGoal(name, description, points);

            case "ChecklistGoal":
                if (data.Length != 7)
                    return null;

                int completed = int.Parse(data[4]);
                int target = int.Parse(data[5]);
                int bonus = int.Parse(data[6]);

                if (target <= 0 || completed < 0 || completed > target)
                    return null;

                ChecklistGoal checklist = new ChecklistGoal(
                    name,
                    description,
                    points,
                    target,
                    bonus
                );

                for (int i = 0; i < completed; i++)
                {
                    checklist.RecordEvent();
                }

                return checklist;

            default:
                return null;
        }
    }

    public int GetGoalCount()
    {
        return _goals.Count;
    }
}
