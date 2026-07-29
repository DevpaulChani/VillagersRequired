namespace VillagersRequired.Models;

public class Composition
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int UserProfileId { get; set; }
    public UserProfile UserProfile { get; set; }
    public int CivilizationId { get; set; }
    public Civilization Civilization { get; set; }
    public List<CompositionUnit> CompositionUnits { get; set; }
}