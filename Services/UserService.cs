using MongoDB.Driver;
using BCrypt.Net;
using KullaniciKayitProjesi.Models;

namespace KullaniciKayitProjesi.Services;

public class UserService
{
    private readonly MongoDbService _mongoDbService;

    public UserService(MongoDbService mongoDbService)
    {
        _mongoDbService = mongoDbService;
    }

    public async Task<User?> GetUserByEmailAsync(string email)
    {
        return await _mongoDbService.Users
            .Find(u => u.Email == email)
            .FirstOrDefaultAsync();
    }

    public async Task<User?> GetUserByIdAsync(string id)
    {
        return await _mongoDbService.Users
            .Find(u => u.Id == id)
            .FirstOrDefaultAsync();
    }

    public async Task<User> CreateUserAsync(RegisterViewModel model)
    {
        var user = new User
        {
            Email = model.Email,
            Password = BCrypt.Net.BCrypt.HashPassword(model.Password),
            FirstName = model.FirstName,
            LastName = model.LastName,
            CreatedAt = DateTime.UtcNow
        };

        await _mongoDbService.Users.InsertOneAsync(user);
        return user;
    }

    public async Task<User?> ValidateUserAsync(string email, string password)
    {
        var user = await GetUserByEmailAsync(email);
        
        if (user == null)
            return null;

        var isPasswordValid = BCrypt.Net.BCrypt.Verify(password, user.Password);
        return isPasswordValid ? user : null;
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        var user = await GetUserByEmailAsync(email);
        return user != null;
    }
} 