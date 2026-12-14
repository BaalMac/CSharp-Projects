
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
        /*
        CLAUDE FIX:
        So having new Random() inside Roll() isnt bad to have since you are Calling it one at a time. However in the event where you need to Call Roll() several times a second, Claude mentions that it can end up seeded from the same clock tick and produce repeated results.
        Meaning that if a player spams Roll() 3 times under the same second, the generator of the first 2 can potentially have the same seed. When you make Random rng = new Random() you are not rerolling the number, you are rerolling the seed and random generator. 

        The fix is to have Random rng = new Random() outside of void Roll and as a private variable like

        > private readonly Random rng = new Random();

        private = only this class can use this variable
        readonly = Can only be read only and cannot be overwritten once after declaring the variable.

        The reason for readonly is a guardrail if the event somewhere in the class so happens to
        re-roll the random. This makes sure that the number chosen from Random rng is never overwritten.
        
        */

        Random rng = new Random();
        int number = rng.Next(0, 37);
        //int number = 0; //test
        string color = Generate(number);


        /*
        //Status
        Console.WriteLine($"Status: {number} {color.ToUpper()}");
        */

        // check if Player Won
        // CLAUDE FIX: Swapped places of green and the check for Black and red. The program will always make sure that when the player selects green they always win.
        if (PlayerColor == color)
        {
            Console.WriteLine($"PLAYER WON!!!: {number} {color.ToUpper()} Earned: ${PlayerBet * 2}");
        }
        else if (PlayerColor == "green")
        {
            Console.WriteLine($"PLAYER WON!!!: {number} {color.ToUpper()} Earned: ${PlayerBet * 35}");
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