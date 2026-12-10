using System.Security.Cryptography.X509Certificates;

public class Program
{
    public static void Main()
    {
        var parsnip = new Crop("Parsnip", 3, 4);
        int DaysLength = 16;
        var player1 = new Player(12);

        for (int present = 0; present <= DaysLength; present++)
        {
            
            if (present >= parsnip.PlantDate && !parsnip.Harvested) 
            {
                parsnip.Grow();
                if (parsnip.IsReady())
                {
                    if(player1.PlayerHarvest())
                    {
                        Console.WriteLine($"Day {present}: {parsnip.Name} status HARVESTED!");
                        parsnip.Harvested = true;
                    }
                    else
                    {
                        Console.WriteLine($"Day {present}: {parsnip.Name} status [{parsnip.DaysGrown}/{parsnip.DaysToHarvest}] READY TO HARVEST!");
                    }
                }
                else if (!parsnip.IsReady() && player1.PlayerHarvest())
                {
                    Console.WriteLine($"Day {present}: PLAYER HARVESTED {parsnip.Name} EARLY, BROKE CROP!");
                    parsnip.Harvested = true;
                }
                else
                {
                    Console.WriteLine($"Day {present}: {parsnip.Name} status [{parsnip.DaysGrown}/{parsnip.DaysToHarvest}] NOT READY!");
                    
                }
            }
            else
            {
                Console.WriteLine($"Day {present}: No crops planted.");
            }
            player1.Time();
        }
        Console.WriteLine($"Finished!");
    }
}

/*
To do:
Fix Parsnip status on day 6-10 because it should be 
able to be ready to harvest untill the player harvests 
it and switches back to no crops planted
*/