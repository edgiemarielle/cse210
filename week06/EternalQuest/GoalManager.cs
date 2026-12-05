using System;

public class GoalManager
{
    private List<Goal> _goals = new List<Goal>();
    private int _score;

    public GoalManager()
    {

    }

    public void Start()
    {
        while (true)
        {
            DisplayPlayerInfo();

            Console.WriteLine("Menu Options:");
            Console.WriteLine("     1. Create New Goal");
            Console.WriteLine("     2. List Goals");
            Console.WriteLine("     3. Save Goals");
            Console.WriteLine("     4. Load Goals");
            Console.WriteLine("     5. Record Event");
            Console.WriteLine("     6. Quit");
            Console.Write("Select a choice from the menu: ");

            string choice = Console.ReadLine();

            if (choice == "1")
            {
                CreateGoal();
            }

            else if (choice == "2")
            {
                ListGoalDetails();
            }

            else if (choice == "3")
            {
                SaveGoals();
            }

            else if (choice == "4")
            {
                LoadGoals();
            }

            else if (choice == "5")
            {
                RecordEvent();
            }

            else if (choice == "6")
            {
                break;
            }

            else
            {
                Console.WriteLine("Invalid choice.");
            }
        }
    }
    public void DisplayPlayerInfo()
    {
        int level = (_score / 300) + 1;
        int pointsToLevelUp = 300 - (_score % 300);

        Console.WriteLine($"You have {_score} points.");
        Console.WriteLine($"Level: {level}");
        Console.WriteLine($"Points needed to level up: {pointsToLevelUp}");
    }
    
    public void ListGoalNames()
    {
        foreach (Goal goal in _goals)
        {
            Console.WriteLine(goal.GetShortName());
        }
    }
    public void ListGoalDetails()
    {
        foreach (Goal goal in _goals)
        {
            Console.WriteLine(goal.GetDetailsString());
        }
    }
    public void CreateGoal()
    {
        Console.WriteLine("The types of Goals are: ");
        Console.WriteLine("     1. Simple Goal");
        Console.WriteLine("     2. Eternal Goal");
        Console.WriteLine("     3. Checklist Goal");
        Console.Write("Which type of goal would you like to create? ");
        string create = Console.ReadLine();

        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine();

        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine();

        Console.Write("What is the point value? ");
        string points = Console.ReadLine();

        Goal goal;
        
        if (create == "1")
        {
            goal = new SimpleGoal(name, description, points);
        }

        else if (create == "2")
        {
            goal = new EternalGoal(name, description, points);
        }

        else if (create == "3")
        {
            Console.WriteLine("How many times does this goal need to be accomplished for a bonus? ");
            string target = Console.ReadLine();

            Console.WriteLine("What is the bonus for accomplishing it that many times? ");
            string bonus = Console.ReadLine();

            goal = new ChecklistGoal(name, description, points, target, bonus);
        }

        else
        {
            Console.WriteLine("Invalid choice.");
            return;
        }

        _goals.Add(goal);
    }
    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals to record.");
            return;
        }

        Console.WriteLine("Which goal did you accomplish? ");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetShortName()}");
        }

        Console.WriteLine("Select a goal number: ");
        if (!int.TryParse(Console.ReadLine(), out int selection) ||
            selection < 1 || selection > _goals.Count)
        {
            Console.WriteLine("Invalid selection.");
            return;
        }

        Goal selectedGoal = _goals[selection - 1];
        if (selectedGoal.IsComplete())
        {
            Console.WriteLine("This goal is already complete.");
            return;
        }

        selectedGoal.RecordEvent();
        _score += selectedGoal.GetPoints();
        if (selectedGoal.IsComplete())
        {
            _score += selectedGoal.GetBonus();
        }
    }
    public void SaveGoals()
    {
        Console.WriteLine("Where do you want to save your goals? ");
        string file = Console.ReadLine();

        using (StreamWriter output = new StreamWriter(file))
        {
            output.WriteLine(_score);

            foreach (Goal goal in _goals)
            {
                output.WriteLine(goal.GetStringRepresentation());
            }
        }

        Console.WriteLine("Goals saved!");
    }
    public void LoadGoals()
    {
        Console.WriteLine("What is the filename for the goal file? ");
        string file = Console.ReadLine();

        string[] lines = File.ReadAllLines(file);
        _score = int.Parse(lines[0]);
        _goals.Clear();

        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split('|');
            string[] typeAndName = parts[0].Split(new char[] { ':' }, 2);

            string type = typeAndName[0].Trim();
            string name = typeAndName[1].Trim();
            string description = parts[1].Trim();
            string points = parts[2].Trim();

            if (type == "Simple Goal")
            {
                SimpleGoal goal = new SimpleGoal(name, description, points);
                if (bool.Parse(parts[3].Trim()))
                {
                    goal.RecordEvent();
                }
                _goals.Add(goal);
            }

            else if (type == "Eternal Goal")
            {
                _goals.Add(new EternalGoal(name, description, points));
            }
            
            else if (type == "Checklist Goal") 
            {
                string completed = parts[3].Trim();
                string target = parts[4].Trim();
                string bonus = parts[5].Trim();

                ChecklistGoal goal = new ChecklistGoal(name, description, points, target, bonus);

                for (int count = 0; count < int.Parse(completed); count++)
                {
                    goal.RecordEvent();
                }
                _goals.Add(goal);
            }
        }
    }
}