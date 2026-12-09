
using System;

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();

        bool running = true;

        while (running)
        {
            Console.WriteLine("\n===== ETERNAL QUEST (Let's Game!) =====");

            manager.DisplayScore();

            Console.WriteLine("\nMenu:");
            Console.WriteLine("1. Create New Goal");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Record Event");
            Console.WriteLine("4. Display Score");
            Console.WriteLine("5. Save Goals");
            Console.WriteLine("6. Load Goals");
            Console.WriteLine("7. Quit");

            Console.Write("\nSelect an option: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    CreateGoal(manager);
                    break;

                case "2":
                    manager.DisplayGoals();
                    break;

                case "3":
                    manager.DisplayGoals();

                    if (manager.GetGoalCount() > 0)
                    {
                        Console.Write("Select a goal number: ");

                        if (int.TryParse(Console.ReadLine(), out int number))
                        {
                            manager.RecordEvent(number - 1);
                        }
                    }
                    break;

                case "4":
                    manager.DisplayScore();
                    break;

                case "5":
                    manager.SaveGoals("goals.txt");
                    break;

                case "6":
                    manager.LoadGoals("goals.txt");
                    break;

                case "7":
                    running = false;
                    Console.WriteLine("Goodbye! Keep working on your Eternal Quest!");
                    break;

                default:
                    Console.WriteLine("Invalid option. Try again.");
                    break;
            }
        }
    }

    static void CreateGoal(GoalManager manager)
    {
        Console.WriteLine("\nChoose a goal type:");
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");

        Console.Write("Your choice: ");

        string type = Console.ReadLine();

        Console.Write("Goal name: ");
        string name = Console.ReadLine();

        Console.Write("Description: ");
        string description = Console.ReadLine();

        Console.Write("Points: ");

        if (!int.TryParse(Console.ReadLine(), out int points) || points < 0)
        {
            Console.WriteLine("Invalid points.");
            return;
        }

        Goal goal = null;

        switch (type)
        {
            case "1":
                goal = new SimpleGoal(name, description, points);
                break;

            case "2":
                goal = new EternalGoal(name, description, points);
                break;

            case "3":
                Console.Write("Target count: ");

                if (!int.TryParse(Console.ReadLine(), out int target) || target <= 0)
                {
                    Console.WriteLine("Invalid target.");
                    return;
                }

                Console.Write("Bonus points: ");

                if (!int.TryParse(Console.ReadLine(), out int bonus) || bonus < 0)
                {
                    Console.WriteLine("Invalid bonus.");
                    return;
                }

                goal = new ChecklistGoal(
                    name,
                    description,
                    points,
                    target,
                    bonus
                );
                break;

            default:
                Console.WriteLine("Invalid goal type.");
                return;
        }

        manager.AddGoal(goal);

        Console.WriteLine("Goal created successfully!");
    }
}
