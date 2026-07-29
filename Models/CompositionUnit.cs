namespace VillagersRequired.Models;

public class CompositionUnit
{
    public int Id { get; set; }
    public int CompositionId { get; set; }
    public Composition Composition { get; set; }
    public int UnitId { get; set; }
    public Unit Unit { get; set; }
    public int BuildingCount { get; set; }
}