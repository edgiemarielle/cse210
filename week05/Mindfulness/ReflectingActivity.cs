using System;

public class ReflectingActivity : Activity
{
    private List<string> _prompts = new List<string>();
    private List<string> _questions = new List<string>();
    private List<string> _promptsLeft = new List<string>();
    private List<string> _questionsLeft = new List<string>();

    public ReflectingActivity() : base("Reflecting", "This activity will help you reflect on times in your life when you have shown strength and resilience. This will help you recognize the power you have and how you can use it in other aspects of your life.", "0")
    {
        _prompts = new List<string> {
            "Think of a time when you stood up for someone else.",
            "Think of a time when you did something really difficult.",
            "Think of a time when you helped someone in need.",
            "Think of a time when you did something truly selfless."
        };

        _questions = new List<string> {
            "Why was this experience meaningful to you?",
            "Have you ever done anything like this before?",
            "How did you get started?",
            "How did you feel when it was complete?",
            "What made this time different than other times when you were not as successful?",
            "What is your favorite thing about this experience?",
            "What could you learn from this experience that applies to other situations?",
            "What did you learn about yourself through this experience?",
            "How can you keep this experience in mind in the future?"
        };

        _promptsLeft = new List<string>(_prompts);
        _questionsLeft = new List<string>(_questions);
        

    }

    public void Run()
    {
        DisplayStartingMessage();

        Console.WriteLine("Consider the following prompt:");
        DisplayPrompt();

        Console.WriteLine("When you have something in mind, press enter to continue.");
        Console.ReadLine();
        Console.WriteLine("Now ponder on each of the following questions as they related to this experience.");
        Console.WriteLine($"You may begin in: ");
        ShowCountDown(5);

        int duration = int.Parse(_duration);
        DateTime end = DateTime.Now.AddSeconds(duration);
        while (DateTime.Now < end)
        {
            DisplayQuestions();

            double secondsLeft = (end - DateTime.Now).TotalSeconds;
            if (secondsLeft > 0)
            {
                int pause = (int)Math.Ceiling(Math.Min(5, secondsLeft));
                ShowSpinner(pause);
            }
        }

        DisplayEndingMessage();
    }

    public string GetRandomPrompt()
    {
        if (_promptsLeft.Count == 0)
        {
            _promptsLeft = new List<string>(_prompts);
        }

        int index = Random.Shared.Next(_promptsLeft.Count);
        string prompt = _promptsLeft[index];
        _promptsLeft.RemoveAt(index);
        return prompt;
    }

    public string GetRandomQuestion()
    {
        if (_questionsLeft.Count == 0)
        {
            _questionsLeft = new List<string>(_questions);
        }

        int index = Random.Shared.Next(_questionsLeft.Count);
        string question = _questionsLeft[index];
        _questionsLeft.RemoveAt(index);
        return question;
    }

    public void DisplayPrompt()
    {
        Console.WriteLine($"---{GetRandomPrompt()}---");
        Console.WriteLine();
    }
    
    public void DisplayQuestions()
    {
        Console.WriteLine($">{GetRandomQuestion()}");
        Console.WriteLine();
    }
}