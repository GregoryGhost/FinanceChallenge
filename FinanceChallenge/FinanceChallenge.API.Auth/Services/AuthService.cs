namespace FinanceChallenge.API.Auth.Services;

using FinanceChallenge.API.Auth.Shared;

using AuthService;

using Google.Protobuf.WellKnownTypes;

using Grpc.Core;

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
        throw new NotImplementedException();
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