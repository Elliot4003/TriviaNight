namespace TriviaNight.Models;

public sealed class UserModel
{
    public Guid Id
    {
        get; 
        private set => field = new Guid();
    }
    public required string Email { get; set; }
    public required string Username { get; set; }
    public required string PasswordHash { get; set; }
    public bool RememberMe { get; set; }
}