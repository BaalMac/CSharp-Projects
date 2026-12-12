public class Player
{
    public int gametime;
    public int PlantHarvested;

    public Player(int plantHarvested)
    {
        PlantHarvested = plantHarvested;
    }

    // Claude: Notes that time on player doesnt need to be here since we can use present date from the for loop to track time. but keep it here just in case player does need to track time.
    public void Time()
    {
        gametime++;
    }

    public bool PlayerHarvest()
    {
        if(gametime == PlantHarvested)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}