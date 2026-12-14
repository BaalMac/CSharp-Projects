public class Roulette
{
    public string PlayerColor { get; }

    public Roulette (string playerColor)
    {
        PlayerColor = playerColor;
    }

    public void Roll()
    {
        Random rng = new Random();
        int number = rng.Next(0, 37);
        string color = Generate(number);
        //private int number = 17; //test

        /*
        //Status
        Console.WriteLine($"Status: {number} {color.ToUpper()}");
        */

        // check if Player Won
        if (PlayerColor == color)
        {
            Console.WriteLine($"PLAYER WON!!!: {number} {color.ToUpper()}");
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