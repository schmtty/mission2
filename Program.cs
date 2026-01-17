
using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Welcome to the dice throwing simulator!");
        Console.Write("How many dice rolls would you like to simulate? ");

        int numberOfRolls = int.Parse(Console.ReadLine());

        DiceRoller roller = new DiceRoller();
        int[] results = roller.RollDice(numberOfRolls);

        Console.WriteLine("\nDICE ROLLING SIMULATION RESULTS");
        Console.WriteLine("Each \"*\" represents 1% of the total number of rolls.");
        Console.WriteLine($"Total number of rolls = {numberOfRolls}.\n");

        // Loop through sums 2–12
        for (int i = 2; i <= 12; i++)
        {
            // Calculate percentage
            double percentage = (results[i] / (double)numberOfRolls) * 100;
            int starCount = (int)Math.Round(percentage);

            Console.Write($"{i}: ");
            Console.WriteLine(new string('*', starCount));
        }

        Console.WriteLine("\nThank you for using the dice throwing simulator. Goodbye!");
    }
}
