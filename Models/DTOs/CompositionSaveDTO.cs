namespace VillagersRequired.Models.DTOs;

// Request shape for POST and PUT. UserProfileId is never accepted from the
// client — it comes from the logged-in user's claims.
public class CompositionSaveDTO
{
    public string Name { get; set; }
    public int CivilizationId { get; set; }
    public List<CompositionUnitSaveDTO> CompositionUnits { get; set; }
}

public class CompositionUnitSaveDTO
{
    public int UnitId { get; set; }
}
