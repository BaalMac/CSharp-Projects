public class Program
{
    public static void Main()
    {
        List<string> Colors = ["black", "red", "green"];

        while (true)
        {
            try
            {
                Console.Write("Choose a Color: Black, Red, Green\n");
                string? input = Console.ReadLine()?.Trim().ToLowerInvariant();
                
                if (string.IsNullOrEmpty(input))
                {
                    Console.WriteLine("Please enter a Color");
                    continue;
                }
                else if (input.Equals("quit", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("... Exiting");
                    break;
                }
                else if (Colors.Contains(input))
                {
                    var RouletteGame = new Roulette(input);
                    RouletteGame.Roll();
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid Color.");
                }
                
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Something went wrong: {ex.Message}");
            }
        }
    }
}