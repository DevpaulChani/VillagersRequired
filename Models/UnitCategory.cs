namespace VillagersRequired.Models;

public class UnitCategory
{
    public int Id { get; set; }
    public string Name { get; set; }
    public List<Unit> Units { get; set; }
}