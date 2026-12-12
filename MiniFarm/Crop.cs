public class Crop
{
    public string Name { get; }
    public int DaysToHarvest { get; }
    public int DaysGrown { get; private set; }

    public int PlantDate { get; }

    /* public static makes it so that this bool can be read from ALL objects in this class. Answer is to delete it. And claude recommends to compute the functioni directly.

    public static bool CropCheck = false;
    */

    public Crop(string name, int plantDate, int daysToHarvest)
    {
        Name = name;
        DaysToHarvest = daysToHarvest;
        PlantDate = plantDate;
    }

    //changed void Grow() to support IsWatered()
    public void Grow()
    {
        if(IsWatered && DaysGrown < DaysToHarvest)
        {
            DaysGrown++;
        }
        IsWatered = false; // dries out whether or not it grew

    }

    /* 
    this => is different from a >=
    Claude Notes:
    IsReady is a property: true when the crop has grown long enough.
    => means "calculated as"; the comparison already gives true/false

    public bool IsReady => DaysGrown >= DaysToHarvest;

    is equivalent to

    public bool IsReady(){
        if(DaysGrown >= DaysToHarvest){
            return true;
        }
        return false;
    }
    */
    public bool IsReady => DaysGrown >= DaysToHarvest;
    /*
    Claude recommends this version which i didnt know u can do that ngl lol
    The bool argument should help fix 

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
    */

    //Add Harvest function and Harvested variable
    public bool Harvested { get; private set;}
    public void Harvest()
    {
        Harvested = true;
    }

    public bool IsWatered { get; private set; }

    public void Water()
    {
        IsWatered = true;
    }

}