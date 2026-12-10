public class Player
{
    public int gametime;
    public int PlantHarvested;

    public Player(int plantHarvested)
    {
        PlantHarvested = plantHarvested;
    }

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