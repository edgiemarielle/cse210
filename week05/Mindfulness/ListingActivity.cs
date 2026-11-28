using System;
using System.Diagnostics;

public class ListingActivity : Activity
{
    private int _count;
    private List<string> _prompts = new List<string>();

    private List<string> _remainingPrompts = new List<string>();

    public ListingActivity() : base("Listing", "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.", "0")
    {
        _count = 0;

        _prompts = new List<string>
        {
            "Who are people that you appreciate?",
            "What are personal strengths of yours?",
            "Who are people that you have helped this week?",
            "When have you felt the Holy Ghost this month?",
            "Who are some of your personal heroes?"
        };

        _remainingPrompts = new List<string>(_prompts);
    }

    public void Run()
    {
        DisplayStartingMessage();
        Console.WriteLine("List as many responses you can to the following prompt:");
        GetRandomPrompt();
        Console.WriteLine("You may begin in: ");
        ShowCountDown(5);
        GetListFromUser();
        Console.WriteLine();

        Console.WriteLine($"You listed {_count} items");
        Console.WriteLine();

        DisplayEndingMessage();
    }

    public void GetRandomPrompt()
    {
        if (_remainingPrompts.Count == 0)
        {
            _remainingPrompts = new List<string>(_prompts);
        }

        int index = Random.Shared.Next(_remainingPrompts.Count);
        Console.WriteLine(_remainingPrompts[index]);
        _remainingPrompts.RemoveAt(index);
    }
    
    public List<string> GetListFromUser()
    {
        List<string> responses = new List<string>();
        DateTime start = DateTime.Now;
        int duration = int.Parse(_duration);

        while ((DateTime.Now - start).TotalSeconds < duration)
        {
            Console.Write(">");
            string response = Console.ReadLine();
            responses.Add(response);
        }

        _count = responses.Count;
        return responses;
    }
}