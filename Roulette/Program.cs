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
                string? PlayerColor_Input = Console.ReadLine()?.Trim().ToLowerInvariant();
                
                Console.Write("How much do you wana bet?\n");
                string? PlayerBet_Input = Console.ReadLine()?.Trim();

                if (string.IsNullOrEmpty(PlayerColor_Input))
                {
                    Console.WriteLine("Please enter a Color");
                    continue;
                }
                else if (PlayerColor_Input.Equals("quit", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("... Exiting");
                    break;
                }
                else if (Colors.Contains(PlayerColor_Input))
                {   
                    if(int.TryParse(PlayerBet_Input, out int PlayerBet) && PlayerBet > 0)
                    {
                        Console.WriteLine($"Betting ${PlayerBet} on {PlayerColor_Input.ToUpper()}");
                        Thread.Sleep(3000); // Makes C# wait for 3 whole seconds
                        var RouletteGame = new Roulette(PlayerColor_Input, PlayerBet);
                        RouletteGame.Roll();
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Please enter a valid number brokie");
                        continue;
                    }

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