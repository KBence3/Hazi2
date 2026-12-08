namespace BookClub;

public class User
{
    public required string MemberId { get; set; }
    public required string Name { get; set; }
    public required string Email { get; set; }
    public required string Role { get; set; }
    public string GetRole() => Role;
}
