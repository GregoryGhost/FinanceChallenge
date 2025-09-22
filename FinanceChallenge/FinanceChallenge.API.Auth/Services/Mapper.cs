namespace FinanceChallenge.API.Auth.Services;

using AuthService;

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
                Crv = null,
                X = null,
                Y = null,
                K = null,
                Extras = null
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
        throw new NotImplementedException();
    }

    public LoginResponse MapLoginTokens(LoginUserResponse dtoValue)
    {
        throw new NotImplementedException();
    }

    public LogoutUserCommand MapLogoutUserCommand(LogoutRequest request)
    {
        throw new NotImplementedException();
    }

    public RefreshAccessTokenCommand MapRefreshAccessCommand(RefreshTokenRequest request)
    {
        throw new NotImplementedException();
    }

    public RefreshTokenResponse MapRefreshAccessToken(RefreshAccessTokenResponse dtoValue)
    {
        throw new NotImplementedException();
    }
}