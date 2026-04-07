namespace FinanceChallenge.API.Auth.Presentation.Services;

using FinanceChallenge.Auth.Protos;

using FinanceChallenge.API.Auth.Application.Authentication.GetJwks;
using FinanceChallenge.API.Auth.Application.Authentication.LoginUser;
using FinanceChallenge.API.Auth.Application.Authentication.LogoutUser;
using FinanceChallenge.API.Auth.Application.Authentication.RefreshAccessToken;
using FinanceChallenge.API.Auth.Application.Authentication.RegisterUser;
using FinanceChallenge.Infrastructure.Core.Implementations;

using Google.Protobuf.WellKnownTypes;

using Grpc.Core;

using Microsoft.Extensions.Logging;

public class AuthenticationService : FinanceChallenge.Auth.Protos.AuthService.AuthServiceBase
{
    private readonly ILogger<AuthenticationService> _logger;
    private readonly IGrpcCustomResultsHandler _customResultsHandler;

    private readonly GetJwksQuery _getJwksEmptyQuery;

    private readonly IGetJwksQueryHandler _getJwksQueryHandler;

    private readonly ILoginUserCommandHandler _loginUserCommandHandler;

    private readonly ILogoutUserCommandHandler _logoutUserCommandHandler;

    private readonly Mapper _mapper;

    private readonly IRefreshAccessTokenHandler _refreshAccessTokenHandler;

    private readonly IRegisterUserCommandHandler _registerUserCommandHandler;

    public AuthenticationService(IGetJwksQueryHandler getJwksQueryHandler, Mapper mapper,
        IRegisterUserCommandHandler registerUserCommandHandler, ILoginUserCommandHandler loginUserCommandHandler,
        ILogoutUserCommandHandler logoutUserCommandHandler, IRefreshAccessTokenHandler refreshAccessTokenHandler,
        IGrpcCustomResultsHandler customResultsHandler, ILogger<AuthenticationService> logger)
    {
        Console.WriteLine("AuthenticationService constructor started");
        _getJwksQueryHandler = getJwksQueryHandler;
        _mapper = mapper;
        _registerUserCommandHandler = registerUserCommandHandler;
        _loginUserCommandHandler = loginUserCommandHandler;
        _logoutUserCommandHandler = logoutUserCommandHandler;
        _refreshAccessTokenHandler = refreshAccessTokenHandler;
        _customResultsHandler = customResultsHandler;
        _logger = logger;
        _getJwksEmptyQuery = new GetJwksQuery();
        Console.WriteLine("AuthenticationService constructor finished");
    }

    public override async Task<JwkSet> GetJwks(Empty request, ServerCallContext context)
    {
        Console.WriteLine("GetJwks called");
        try
        {
            var dto = await _getJwksQueryHandler.HandleAsync(_getJwksEmptyQuery, context.CancellationToken);
            if (dto.IsFailure)
                throw _customResultsHandler.MatchProblem(dto.Error);

            return _mapper.MapJwks(dto.Value);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in GetJwks: {ex}");
            _logger.LogError(ex, "Error in GetJwks");
            throw;
        }
    }

    public override async Task<LoginResponse> Login(LoginRequest request, ServerCallContext context)
    {
        Console.WriteLine($"Login called for {request.Name}");
        try
        {
            var command = _mapper.MapLoginUserCommand(request);
            var dto = await _loginUserCommandHandler.HandleAsync(command, context.CancellationToken);
            if (dto.IsFailure)
                throw _customResultsHandler.MatchProblem(dto.Error);

            return _mapper.MapLoginTokens(dto.Value);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in Login: {ex}");
            _logger.LogError(ex, "Error in Login for {User}", request.Name);
            throw;
        }
    }

    public override async Task<Empty> Logout(LogoutRequest request, ServerCallContext context)
    {
        Console.WriteLine("Logout called");
        try
        {
            var command = _mapper.MapLogoutUserCommand(request);
            var dto = await _logoutUserCommandHandler.HandleAsync(command, context.CancellationToken);
            if (dto.IsFailure)
                throw _customResultsHandler.MatchProblem(dto.Error);

            return new Empty();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in Logout: {ex}");
            _logger.LogError(ex, "Error in Logout");
            throw;
        }
    }

    public override async Task<RefreshTokenResponse> RefreshAccessToken(RefreshTokenRequest request, ServerCallContext context)
    {
        Console.WriteLine("RefreshAccessToken called");
        try
        {
            var command = _mapper.MapRefreshAccessCommand(request);
            var dto = await _refreshAccessTokenHandler.HandleAsync(command, context.CancellationToken);
            if (dto.IsFailure)
                throw _customResultsHandler.MatchProblem(dto.Error);

            return _mapper.MapRefreshAccessToken(dto.Value);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in RefreshAccessToken: {ex}");
            _logger.LogError(ex, "Error in RefreshAccessToken");
            throw;
        }
    }

    public override async Task<Empty> RegisterUser(RegisterUserRequest request, ServerCallContext context)
    {
        Console.WriteLine($"RegisterUser called for {request.Name}");
        try
        {
            var command = _mapper.MapRegisterUser(request);
            var dto = await _registerUserCommandHandler.HandleAsync(command, context.CancellationToken);
            if (dto.IsFailure)
                throw _customResultsHandler.MatchProblem(dto.Error);

            return new Empty();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in RegisterUser: {ex}");
            _logger.LogError(ex, "Error in RegisterUser for {User}", request.Name);
            throw;
        }
    }
}
