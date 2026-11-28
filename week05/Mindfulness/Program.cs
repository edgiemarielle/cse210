// As part of showing creativity and exceeding requirements, I chose one of the suggested ideas to make sure no random prompts/questions are selected until they have all been used at least once in that session.

using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hi there! Welcome to the Mindfulness Project :)");
        Console.WriteLine();

        while (true)
        {
            
            Console.WriteLine("Menu Options:");
            Console.WriteLine("     1. Start Breathing Activity");
            Console.WriteLine("     2. Start Reflecting Activity");
            Console.WriteLine("     3. Start Listing Activity");
            Console.WriteLine("     4. Quit");
            Console.Write("Select a choice from the menu: ");

            string choice = Console.ReadLine();

            if (choice == "1")
            {
                BreathingActivity activity = new BreathingActivity();
                activity.Run();
            }

            else if (choice == "2")
            {
                ReflectingActivity activity = new ReflectingActivity();
                activity.Run();
            }

            else if (choice == "3")
            {
                ListingActivity activity = new ListingActivity();
                activity.Run();
            }

            else if (choice == "4")
            {
                break;
            }

            else
            {
                Console.WriteLine("Invalid selection. Choose again.");
                Console.WriteLine();
            }
        }
    }
}