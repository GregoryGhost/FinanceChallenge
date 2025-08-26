namespace FinanceChallenge.API.Auth.Services;

using System.Security.Cryptography;

using FinanceChallenge.API.Auth.Shared;

using AuthService;

using FinanceChallenge.API.Auth.Shared.Models;

using Google.Protobuf.WellKnownTypes;

using Grpc.Core;

using Microsoft.EntityFrameworkCore;

public class UserService: AuthService.AuthServiceBase
{
    private readonly AppDbContext _context;

    public UserService(AppDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public override async Task<Empty> RegisterUser(RegisterUserRequest request, ServerCallContext context)
    {
        var name = request.Name;
        var password = request.Password;
        if (await _context.Users.AnyAsync(u => u.Name == name))
        {
            throw new InvalidOperationException("Пользователь с таким именем уже существует.");
        }

        var saltBytes = RandomNumberGenerator.GetBytes(16); // 128 bit
        var salt = Convert.ToBase64String(saltBytes);

        var hash = HashPassword(password, saltBytes);
        
        var user = new User
        {
            Name = name,
            PasswordHash = hash,
            PasswordSalt = salt
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return new Empty();
    }
    
    private static string HashPassword(string password, byte[] salt)
    {
        using var deriveBytes = new Rfc2898DeriveBytes(password, salt, 100_000, HashAlgorithmName.SHA256);
        return Convert.ToBase64String(deriveBytes.GetBytes(32)); //256 bit
    }
    
    /// <inheritdoc />
    public override async Task<Empty> Login(LoginRequest request, ServerCallContext context)
    {
        throw new NotImplementedException();
    }

    /// <inheritdoc />
    public override async Task<Empty> Logout(LogoutRequest request, ServerCallContext context)
    {
        throw new NotImplementedException();
    }
}