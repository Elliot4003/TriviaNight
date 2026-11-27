using Microsoft.EntityFrameworkCore;
using TriviaNight.Interfaces;
using TriviaNight.Models;

namespace TriviaNight.Repositories;

public class UserRepository : IUserRepository
{
    private readonly TriviaNightDbContext _context;

    public UserRepository(TriviaNightDbContext context)
    {
        _context = context;
    }

    public async Task AddUserAsync(UserModel user)
    {
        await _context.AddAsync(user);

        await _context.SaveChangesAsync();
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        return await _context.Users.AnyAsync(u => u.Email == email);
    }

    public async Task<bool> UsernameExistsAsync(string username)
    {
        return await _context.Users.AnyAsync(u => u.Username == username);
    }

    public async Task<UserModel?> GetUserAsync(string email)
    {
        return await _context.Users.SingleOrDefaultAsync(u => u.Email == email);
    }
}
