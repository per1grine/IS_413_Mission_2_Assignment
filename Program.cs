using System.ComponentModel.DataAnnotations;

internal class Program
{
    private static void Main(string[] args)
    {
        System.Console.WriteLine("Welcome to the dice throwing simulator!");
        System.Console.WriteLine("How many dice would you like to simulate?");
        int rolls = int.Parse(System.Console.ReadLine());

        System.Random rand = new System.Random();
        int[] results = new int[13];

        for (int i = 0; i < rolls; i++)
        {
            int int1 = rand.Next(1, 7);
            int int2 = rand.Next(1, 7);
            int sum = int1 + int2;

            results[sum] += 1;
        }

        System.Console.WriteLine("DICE ROLLING SIMULATOR RESULTS");
        System.Console.WriteLine("Each '*' represents 1% of the total number of rolls");
        System.Console.WriteLine("Total number of rolls = " + rolls + ".");
        System.Console.WriteLine();

        for (int i = 2; i < results.Length; i++)
        {
            int percentage = (results[i] * 100) / rolls;
            System.Console.WriteLine($"{i}: {new string('*', percentage)}");
        }
    }
}