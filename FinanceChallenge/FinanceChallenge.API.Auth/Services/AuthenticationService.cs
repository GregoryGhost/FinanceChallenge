namespace FinanceChallenge.API.Auth.Services;

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

using FinanceChallenge.API.Auth.Domain;

using AuthService;

using CSharpFunctionalExtensions;

using FinanceChallenge.API.Auth.Application.Abstractions.Data;
using FinanceChallenge.API.Auth.Application.Authentication.Common;
using FinanceChallenge.API.Auth.Application.Authentication.GetJwks;
using FinanceChallenge.API.Auth.Application.Authentication.LoginUser;
using FinanceChallenge.API.Auth.Application.Authentication.LogoutUser;
using FinanceChallenge.API.Auth.Application.Authentication.RefreshAccessToken;
using FinanceChallenge.API.Auth.Application.Authentication.RegisterUser;
using FinanceChallenge.API.Auth.Domain.Authorization;
using FinanceChallenge.Core.Infrastructure;

using Google.Protobuf.WellKnownTypes;

using Grpc.Core;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

public class AuthenticationService: AuthService.AuthServiceBase
{
    private readonly IApplicationDbContext _dbContext;
    private readonly JwtSettings _jwtSettings;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly JwkService _jwkService;
    private readonly IGetJwksQueryHandler _getJwksQueryHandler;
    private readonly Mapper _mapper;
    private readonly IRegisterUserCommandHandler _registerUserCommandHandler;
    private readonly ILoginUserCommandHandler _loginUserCommandHandler;
    private readonly ILogoutUserCommandHandler _logoutUserCommandHandler;
    private readonly IRefreshAccessTokenHandler _refreshAccessTokenHandler;
    private readonly IGrpcCustomResultsHandler _customResultsHandler;

    private readonly GetJwksQuery _getJwksEmptyQuery;

    public AuthenticationService(IApplicationDbContext dbContext, JwtSettings jwtSettings, IPasswordHasher<User> passwordHasher, JwkService jwkService)
    {
        _dbContext = dbContext;
        _jwtSettings = jwtSettings;
        _passwordHasher = passwordHasher;
        _jwkService = jwkService;
        _getJwksEmptyQuery = new GetJwksQuery();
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
    public override async Task<Empty> Logout(LogoutRequest request, ServerCallContext context)
    {
        var command = _mapper.MapLogoutUserCommand(request);
        var dto = await _logoutUserCommandHandler.HandleAsync(command, context.CancellationToken);
        if (dto.IsFailure)
            throw _customResultsHandler.MatchProblem(dto.Error);

        return new Empty();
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
}