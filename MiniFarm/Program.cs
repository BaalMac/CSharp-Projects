public class Program
{
    public static void Main()
    {
        var parsnip = new Crop("Parsnip", 0, 4);
        int DaysLength = 20;
        var player1 = new Player(7);

        for (int present = 0; present <= DaysLength; present++)
        {
            
            if (present % 2 == 0)
            {
                parsnip.Water();
            }

            // added a water function
            bool wasWatered = parsnip.IsWatered;
            if (wasWatered)
            {
                parsnip.Grow();
            }

            if (present >= parsnip.PlantDate && !parsnip.Harvested) 
            {

                //What Claude recommends.
                // these bool variables makes each branch readable as a sentence.
                bool ready = parsnip.IsReady;
                bool harvestAttempt = player1.PlayerHarvest();

                if (harvestAttempt && ready)
                {
                    Console.WriteLine($"Day {present}: {parsnip.Name} status HARVESTED!");
                    parsnip.Harvest();
                }
                else if (harvestAttempt && !ready)
                {
                    Console.WriteLine($"Day {present}: PLAYER HARVESTED {parsnip.Name} EARLY, BROKE CROP!");
                    parsnip.Harvest();
                }
                else if (ready)z
                {
                    Console.WriteLine($"Day {present}: {parsnip.Name} status [{parsnip.DaysGrown}/{parsnip.DaysToHarvest}] READY TO HARVEST! Watered today? [{(wasWatered ? "YES" : "NO")}]");
                }
                else
                {
                    Console.WriteLine($"Day {present}: {parsnip.Name} status [{parsnip.DaysGrown}/{parsnip.DaysToHarvest}]. Did player water crop? [{(wasWatered ? "YES" : "NO")}]. NOT READY!");
                }
            }

            /*
                Claude Flags this as too much if statments and keeps repeating.
                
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
                */

            else
            {
                Console.WriteLine($"Day {present}: No crops planted.");
            }            

            player1.Time();
        }
        Console.WriteLine($"Finished!");
    }
}