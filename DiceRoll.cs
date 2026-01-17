
using System;

public class DiceRoller
{
    private Random rand = new Random();

    public int[] RollDice(int numberOfRolls)
    {
        int[] results = new int[13]; // Only indices 2–12 will be used

        for (int i = 0; i < numberOfRolls; i++)
        {
            int die1 = rand.Next(1, 7);
            int die2 = rand.Next(1, 7);
            int sum = die1 + die2;

            results[sum]++;
        }

        return results;
    }
}
