using System;
using System.Threading.Tasks;
using GRES.Data;
using GRES.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace GRES.Services.PreInitilization.Auth;

public class AuthService(DBContext context) : IPreInitilizationService
{
    private readonly DbSet<User> _data = context.Set<User>();
    private readonly DBContext _context = context;
    public async Task RegistrationAsync(string nickname, string key)
    {
        var hash = BCrypt.Net.BCrypt.EnhancedHashPassword(key);
        
        User user = new()
        {
            Nickname = nickname,
            MasterKeyHash = hash
        };
        _data.Add(user);
        
        await _context.SaveChangesAsync();
    }
}
