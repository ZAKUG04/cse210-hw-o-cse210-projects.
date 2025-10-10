using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;
    private int _level;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
        _level = 1;
    }

    public void Start()
    {
        bool quit = false;
        while (!quit)
        {
            Console.WriteLine();
            Console.WriteLine("Welcome to Eternal Quest");
            Console.WriteLine($"Score: {_score}  | Level: {_level}");
            Console.WriteLine("1.Create a new goal");
            Console.WriteLine("2.Show goal names");
            Console.WriteLine("3.Show goal details");
            Console.WriteLine("4.Record progress");
            Console.WriteLine("5.Save your progress");
            Console.WriteLine("6.Load progress");
            Console.WriteLine("7.Exit adventure");
            Console.Write("Pick an option (1-7): ");
            string choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    CreateGoal();
                    break;
                case "2":
                    ListGoalNames();
                    break;
                case "3":
                    ListGoalDetails();
                    break;
                case "4":
                    RecordEvent();
                    break;
                case "5":
                    SaveGoals();
                    break;
                case "6":
                    LoadGoals();
                    break;
                case "7":
                    quit = true;
                    Console.WriteLine("Adventure paused! Come back soon, hero!");
                    break;
                default:
                    Console.WriteLine("Invalid option. Try again, champ!");
                    break;
            }
        }
    }

    private void DisplayPlayerInfo()
    {
        Console.WriteLine($"Your total score: {_score}");
        Console.WriteLine($"Current level: {_level} (next level at {(_level * 1000)} points)");
    }

    private void ListGoalNames()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine(":/ No goals yet. Time to add some!");
            return;
        }

        Console.WriteLine("Your goals:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].ShortName}");
        }
    }

    private void ListGoalDetails()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine(":/ No goals yet. Let's create one!");
            return;
        }

        Console.WriteLine(" Goal details:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }

        DisplayPlayerInfo();
    }

    private void CreateGoal()
    {
        Console.WriteLine("Choose your goal type:");
        Console.WriteLine("1.Simple Goal");
        Console.WriteLine("2.Eternal Goal");
        Console.WriteLine("3.Checklist Goal");
        Console.Write("Type (1-3): ");
        string type = Console.ReadLine();

        Console.Write("Name your goal: ");
        string shortName = Console.ReadLine();
        Console.Write("Describe it briefly: ");
        string desc = Console.ReadLine();

        int points = PromptForInt("Points for completing it: ");

        switch (type)
        {
            case "1":
                _goals.Add(new SimpleGoal(shortName, desc, points));
                Console.WriteLine("Simple goal added!");
                break;
            case "2":
                _goals.Add(new EternalGoal(shortName, desc, points));
                Console.WriteLine("Eternal goal added!");
                break;
            case "3":
                int target = PromptForInt("How many times to complete it? ");
                int bonus = PromptForInt("Bonus points when done: ");
                _goals.Add(new ChecklistGoal(shortName, desc, points, target, bonus));
                Console.WriteLine("Checklist goal added!");
                break;
            default:
                Console.WriteLine("Invalid type. Goal not created.");
                break;
        }
    }

    private void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You have no goals to record yet!");
            return;
        }

        Console.WriteLine("Which goal did you make progress on?");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }

        int choice = PromptForInt($"Choose (1-{_goals.Count}): ") - 1;
        if (choice < 0 || choice >= _goals.Count)
        {
            Console.WriteLine("Invalid selection.");
            return;
        }

        Goal g = _goals[choice];
        int gained = g.RecordEvent();

        if (gained > 0)
        {
            int oldLevel = _level;
            _score += gained;
            UpdateLevel();
            Console.WriteLine($"You earned {gained} points!");
            if (_level > oldLevel)
            {
                Console.WriteLine($":) LEVEL UP! You're now level {_level}! Keep it up!");
            }
            if (g.IsComplete())
            {
                Console.WriteLine("Goal fully completed! Awesome job!");
            }
        }
        else
        {
            Console.WriteLine("-_- No points awarded (maybe it was already done).");
        }

        Console.WriteLine($"Total score: {_score}");
    }

    private void SaveGoals()
    {
        Console.Write("Filename to save (e.g. save.txt): ");
        string filename = Console.ReadLine();

        try
        {
            using (StreamWriter writer = new StreamWriter(filename))
            {
                writer.WriteLine($"Score:{_score}");
                foreach (Goal g in _goals)
                {
                    writer.WriteLine(g.GetStringRepresentation());
                }
            }
            Console.WriteLine($"✅ Saved to {filename}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error saving: {ex.Message}");
        }
    }

    private void LoadGoals()
    {
        Console.Write("Filename to load (e.g. save.txt): ");
        string filename = Console.ReadLine();

        if (!File.Exists(filename))
        {
            Console.WriteLine("File not found.");
            return;
        }

        try
        {
            string[] lines = File.ReadAllLines(filename);
            List<Goal> loaded = new List<Goal>();
            int loadedScore = 0;

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                if (line.StartsWith("Score:"))
                {
                    string value = line.Substring("Score:".Length);
                    int.TryParse(value, out loadedScore);
                    continue;
                }

                string[] partsColon = line.Split(':', 2);
                if (partsColon.Length != 2) continue;

                string type = partsColon[0];
                string rest = partsColon[1];
                string[] fields = rest.Split('|');

                if (type == "Simple" && fields.Length == 4)
                {
                    SimpleGoal sg = new SimpleGoal(fields[0], fields[1], int.Parse(fields[2]));
                    if (bool.Parse(fields[3])) sg.RecordEvent();
                    loaded.Add(sg);
                }
                else if (type == "Eternal" && fields.Length == 3)
                {
                    loaded.Add(new EternalGoal(fields[0], fields[1], int.Parse(fields[2])));
                }
                else if (type == "Checklist" && fields.Length == 6)
                {
                    ChecklistGoal cg = new ChecklistGoal(fields[0], fields[1], int.Parse(fields[2]), int.Parse(fields[4]), int.Parse(fields[5]));
                    for (int i = 0; i < int.Parse(fields[3]) && i < int.Parse(fields[4]); i++)
                        cg.RecordEvent();
                    loaded.Add(cg);
                }
            }

            _goals = loaded;
            _score = loadedScore;
            UpdateLevel();

            Console.WriteLine($"Loaded from {filename}. Score: {_score}, Goals: {_goals.Count}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading: {ex.Message}");
        }
    }

    private int PromptForInt(string prompt)
    {
        int value;
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            if (int.TryParse(input, out value) && value >= 0) return value;
            Console.WriteLine("Enter a valid non-negative number.");
        }
    }

    private void UpdateLevel()
    {
        _level = (_score / 1000) + 1;
    }
}
