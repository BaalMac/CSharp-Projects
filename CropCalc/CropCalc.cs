using System;
using System.Collections.Generic;

public record SeedInfo(int BuyInPrice, int DaystoHarvest, int HarvestPrice);

public class CropCalc
{
    public static void Main()
    {
        var seeds = new Dictionary<string, SeedInfo>(StringComparer.OrdinalIgnoreCase)
        {
            {"Parsnip", new SeedInfo(20, 4, 35)},
            {"Carrot", new SeedInfo(15, 3, 35)},
            {"Beet", new SeedInfo(10, 6, 100)}
        }; 

        List<string> crops = [];

        foreach(var info in seeds)
        {
            crops.Add(info.Key);
        }
        Console.Write("Printing List: ");
        Console.Write(string.Join(", ", crops));

        Console.Write("\nCrop Math for Stardew\n");

        while (true)
        {
            Console.Write("Enter Crop name and how many in quantity (or 'quit' to exit): \n");
            string? input = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(input))
            {
                continue;
            } 

            if (input.Equals("quit", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Exiting...");
                break;
            }
            /* 
            //Old Bool-If Else statement that i fucked arround and find out (using google Gemini lol)
            bool exists = crops.Any(c => c.Equals(input, StringComparison.OrdinalIgnoreCase));

            if (exists)
            {
                Console.WriteLine($"Found {input}? How much did you buy?\n");
                int quantity = int.Parse(Console.ReadLine()!);
                var infodump = seeds[input];

                Console.WriteLine($"You bought {quantity} worth of {input} costing {quantity * infodump.BuyInPrice}g");
                Console.WriteLine($"in {infodump.DaystoHarvest} Days, you will yield {quantity * infodump.HarvestPrice}g!");
            }
            else
            {
                Console.WriteLine($"Unable to find {input}... try again.\n");
            }
            */

            // this if-statment is what claude told me to do instead of the boolean-if else statement
            if (seeds.TryGetValue(input, out var crop))
            {
                Console.WriteLine($"Found {input}? How much did you buy?");
                int quantity = int.Parse(Console.ReadLine()!);
                Console.WriteLine($"You bought {quantity} worth of {input} costing {quantity * crop.BuyInPrice}g!");
                Console.WriteLine($"in {crop.DaystoHarvest} Days, you will yield {quantity * crop.HarvestPrice}g!");
            }
            else
            {
                Console.WriteLine($"Unable to find {input}... try again.\n");
            }
        }
    }
}