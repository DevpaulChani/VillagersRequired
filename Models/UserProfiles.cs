namespace VillagersRequired.Models;

public class UserProfile
{
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string IdentityUserId { get; set; }
    public List<Composition> Compositions { get; set; }
}