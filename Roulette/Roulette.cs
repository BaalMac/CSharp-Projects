using System.Formats.Asn1;

public class Roulette
{
    public string PlayerColor { get; }
    
    public int PlayerBet { get; }

    public Roulette (string playerColor, int playerBet)
    {
        PlayerColor = playerColor;
        PlayerBet = playerBet;
    }

    public void Roll()
    {
        Random rng = new Random();
        int number = rng.Next(0, 37);
        //int number = 0; //test
        string color = Generate(number);


        /*
        //Status
        Console.WriteLine($"Status: {number} {color.ToUpper()}");
        */

        // check if Player Won
        if (PlayerColor == "green")
        {
            Console.WriteLine($"PLAYER WON!!!: {number} {color.ToUpper()} Earned: ${PlayerBet * 35}");
        }
        else if (PlayerColor == color)
        {
            Console.WriteLine($"PLAYER WON!!!: {number} {color.ToUpper()} Earned: ${PlayerBet * 2}");
        }
        else
        {
            Console.WriteLine("PLAYER LOST... all ur monie mine :)");
        }
    }

    private string Generate(int num)
    {
        // Generates Status
        // if statement for every 0 [GREEN]
        if ( num == 0 )
        {
            return "green";
        }

        // if statemetn for every EVEN [RED]
        else if (num % 2 == 0)
        {
            return "red";
        }
        // if statement for every ODD [BLACK]
        else
        {
            return "black";
        }
    }
}