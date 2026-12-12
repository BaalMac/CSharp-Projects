using System;
using System.Collections.Generic;

// public record is equivalent to Python's classes
public record SeedInfo(int BuyInPrice, int DaystoHarvest, int HarvestPrice);

public class CropCalc
{
    public static void Main()
    {
        //Makes the class for Stardew valley crops + adding ignore case sensitive
        var seeds = new Dictionary<string, SeedInfo>(StringComparer.OrdinalIgnoreCase) 
        {
            {"Parsnip", new SeedInfo(20, 4, 35)},
            {"Carrot", new SeedInfo(15, 3, 35)},
            {"Beet", new SeedInfo(10, 6, 100)}
        }; 

        //makes an empty list called crops
        List<string> crops = [];

        //This foreach method adds the name of the Crops availabe in the Seeds[list] and lists them for the user.
        foreach(var info in seeds)
        {
            crops.Add(info.Key);
        }
        Console.Write("Printing List: ");
        Console.Write(string.Join(", ", crops)); // prints the crops[list] seperated by ", "

        Console.Write("\nCrop Math for Stardew\n");

        // initializes a while loop that continues to loop unless the user breaks it with the quit command
        while (true)
        {
            Console.Write("Enter Crop name and how many in quantity (or 'quit' to exit): \n");
            /*
            The "?" prevents crashes when given a null variable, they are both doing two different things/
            string? allows the input to be null
            .ReadLine()?.Trim() protects Trim if theres a null. It will only call .Trim() if the result isn't null 
            */
            string? input = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(input)) //checks if input is NULL or empty ""
            {
                continue;
            } 

            if (input.Equals("quit", StringComparison.OrdinalIgnoreCase)) // checks if the input is "quit" and it will break the loop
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
                //int quantity = int.Parse(Console.ReadLine()!); //! ignores NULL

                /*
                This if-statment needs some context because this bish heavy. blame claude
                1.)what its doing first is Console.readline() to grab user input.
                2.)int.TryParse tries to turn the user input into a whole number and output it as the int Quantity
                    - TryParse checks if turning the Console.ReadLine() into an int was sucessfull.
                    - if user input is a string like "five", int.TryParse would fail and will return a False.
                        - and because it has that >out int quantity, the quantity would return a 0
                3.) final if-statement would look like this:

                    if (!False || quantity < 1)
                
                TLDR: if-statement checks if there are any bad inputs like text or numbers less than 1, and loops it back to the start.
                */
                if (!int.TryParse(Console.ReadLine(), out int quantity) || quantity < 1)
                {
                    Console.WriteLine("Enter a whole number, 1 or more.");
                    continue;
                }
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