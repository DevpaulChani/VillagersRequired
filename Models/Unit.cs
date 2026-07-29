namespace VillagersRequired.Models;

public class Unit
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int UnitCategoryId { get; set; }
    public UnitCategory UnitCategory { get; set; }
    public int FoodCost { get; set; }
    public int WoodCost { get; set; }
    public int GoldCost { get; set; }
    public int TrainTimeSeconds { get; set; }
}