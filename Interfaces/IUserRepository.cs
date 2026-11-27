using TriviaNight.Models;

namespace TriviaNight.Interfaces;

public interface IUserRepository
{
    Task AddUserAsync(UserModel user);
    Task<bool> EmailExistsAsync(string email);
    Task<bool> UsernameExistsAsync(string username);
    Task<UserModel?> GetUserAsync(string email);
}