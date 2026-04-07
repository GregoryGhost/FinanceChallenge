namespace FinanceChallenge.API.Auth.Presentation.Services;

using FinanceChallenge.Auth.Protos;

using FinanceChallenge.API.Auth.Application.Authentication.GetJwks;
using FinanceChallenge.API.Auth.Application.Authentication.LoginUser;
using FinanceChallenge.API.Auth.Application.Authentication.LogoutUser;
using FinanceChallenge.API.Auth.Application.Authentication.RefreshAccessToken;
using FinanceChallenge.API.Auth.Application.Authentication.RegisterUser;

public class Mapper
{
    public JwkSet MapJwks(GetJwksResponse dto)
    {
        var jwks = new[]
        {
            new Jwk
            {
                Kty = dto.KeyType,
                Kid = dto.KeyType,
                Use = dto.KeyUse,
                Alg = dto.CryptAlgorithm,
                N = dto.CryptModulus,
                E = dto.CryptExponent,
                Crv = string.Empty,
                X = string.Empty,
                Y = string.Empty,
                K = string.Empty,
                Extras = string.Empty
            }
        };

        return new JwkSet
        {
            Keys = { jwks }
        };
    }

    public RegisterUserCommand MapRegisterUser(RegisterUserRequest request)
    {
        return new RegisterUserCommand
        {
            Name = request.Name,
            Password = request.Password,
        };
    }

    public LoginUserCommand MapLoginUserCommand(LoginRequest request)
    {
        return new LoginUserCommand
        {
            Name = request.Name,
            Password = request.Password,
        };
    }

    public LoginResponse MapLoginTokens(LoginUserResponse dto)
    {
        return new LoginResponse
        {
            AccessToken = dto.AccessToken,
            ExpiresIn = dto.ExpiresIn,
            RefreshToken = dto.RefreshToken,
        };
    }

    public LogoutUserCommand MapLogoutUserCommand(LogoutRequest request)
    {
        return new LogoutUserCommand
        {
            RefreshToken = request.RefreshToken
        };
    }

    public RefreshAccessTokenCommand MapRefreshAccessCommand(RefreshTokenRequest request)
    {
        return new RefreshAccessTokenCommand
        {
            RefreshToken = request.RefreshToken
        };
    }

    public RefreshTokenResponse MapRefreshAccessToken(RefreshAccessTokenResponse dto)
    {
        return new RefreshTokenResponse
        {
            AccessToken = dto.AccessToken,
            RefreshToken = dto.RefreshToken,
            ExpiresIn = dto.ExpiresIn,
        };
    }
}