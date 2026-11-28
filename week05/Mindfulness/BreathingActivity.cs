using System;
using System.Diagnostics;

public class BreathingActivity : Activity
{
    public BreathingActivity() : base("Breathing Activity", "This activity will help you relax by walking your through breathing in and out slowly. Clear your mind and focus on your breathing.", "0")
    {
        
    }
    
    public void Run()
    {
        DisplayStartingMessage();

        int duration = int.Parse(_duration);
        DateTime end = DateTime.Now.AddSeconds(duration);

        while (DateTime.Now < end)
        {
            Console.WriteLine("Breathe in...");
            int remaining = (int)Math.Ceiling((end - DateTime.Now).TotalSeconds);
            ShowCountDown(Math.Min(5, remaining));

            if (DateTime.Now >= end)
            {
                break;
            }

            Console.WriteLine("Breathe out...");
            remaining = (int)Math.Ceiling((end - DateTime.Now).TotalSeconds);
            ShowCountDown(Math.Min(7, remaining));
        } 

        DisplayEndingMessage();
    }
}