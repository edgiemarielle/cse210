// In GoalManager.cs, I added a calculation to determine whether the user can level up to the goal/game. It helps them see how many points they still need in order to level up.


using System;

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}