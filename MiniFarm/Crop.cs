using System.Net;

public class Crop
{
    public string Name { get; }
    public int DaysToHarvest { get; }
    public int DaysGrown { get; private set; }

    public int PlantDate;

    public static bool CropCheck = false;

    public bool Harvested = false;

    public Crop(string name, int plantDate, int daysToHarvest)
    {
        Name = name;
        DaysToHarvest = daysToHarvest;
        PlantDate = plantDate;
    }

    public void Grow()
    {
        if(DaysGrown < DaysToHarvest)
        {
            DaysGrown++;
            if (DaysGrown == DaysToHarvest)
            {
                CropCheck = true;
            }
        }

    }

    public bool IsReady()
    {
        if(CropCheck)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}