namespace FinanceChallenge.API.Auth.Presentation.Services;

using AuthService;

using FinanceChallenge.API.Auth.Application.Authentication.GetJwks;
using FinanceChallenge.API.Auth.Application.Authentication.LoginUser;
using FinanceChallenge.API.Auth.Application.Authentication.LogoutUser;
using FinanceChallenge.API.Auth.Application.Authentication.RefreshAccessToken;
using FinanceChallenge.API.Auth.Application.Authentication.RegisterUser;
using FinanceChallenge.Infrastructure.Core.Implementations;

using Google.Protobuf.WellKnownTypes;

using Grpc.Core;

public class AuthenticationService : AuthService.AuthServiceBase
{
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
        IGrpcCustomResultsHandler customResultsHandler)
    {
        _getJwksQueryHandler = getJwksQueryHandler;
        _mapper = mapper;
        _registerUserCommandHandler = registerUserCommandHandler;
        _loginUserCommandHandler = loginUserCommandHandler;
        _logoutUserCommandHandler = logoutUserCommandHandler;
        _refreshAccessTokenHandler = refreshAccessTokenHandler;
        _customResultsHandler = customResultsHandler;
        _getJwksEmptyQuery = new GetJwksQuery();
    }

    /// <inheritdoc />
    public override async Task<JwkSet> GetJwks(Empty request, ServerCallContext context)
    {
        var dto = await _getJwksQueryHandler.HandleAsync(_getJwksEmptyQuery, context.CancellationToken);
        if (dto.IsFailure)
            throw _customResultsHandler.MatchProblem(dto.Error);

        var response = _mapper.MapJwks(dto.Value);

        return response;
    }

    /// <inheritdoc />
    public override async Task<LoginResponse> Login(LoginRequest request, ServerCallContext context)
    {
        var command = _mapper.MapLoginUserCommand(request);
        var dto = await _loginUserCommandHandler.HandleAsync(command, context.CancellationToken);
        if (dto.IsFailure)
            throw _customResultsHandler.MatchProblem(dto.Error);

        var response = _mapper.MapLoginTokens(dto.Value);

        return response;
    }

    /// <inheritdoc />
    public override async Task<Empty> Logout(LogoutRequest request, ServerCallContext context)
    {
        var command = _mapper.MapLogoutUserCommand(request);
        var dto = await _logoutUserCommandHandler.HandleAsync(command, context.CancellationToken);
        if (dto.IsFailure)
            throw _customResultsHandler.MatchProblem(dto.Error);

        return new Empty();
    }

    /// <inheritdoc />
    public override async Task<RefreshTokenResponse> RefreshAccessToken(RefreshTokenRequest request, ServerCallContext context)
    {
        var command = _mapper.MapRefreshAccessCommand(request);
        var dto = await _refreshAccessTokenHandler.HandleAsync(command, context.CancellationToken);
        if (dto.IsFailure)
            throw _customResultsHandler.MatchProblem(dto.Error);

        var response = _mapper.MapRefreshAccessToken(dto.Value);

        return response;
    }

    /// <inheritdoc />
    public override async Task<Empty> RegisterUser(RegisterUserRequest request, ServerCallContext context)
    {
        var command = _mapper.MapRegisterUser(request);
        var dto = await _registerUserCommandHandler.HandleAsync(command, context.CancellationToken);
        if (dto.IsFailure)
            throw _customResultsHandler.MatchProblem(dto.Error);

        return new Empty();
    }
}