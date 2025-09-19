namespace FinanceChallenge.API.Auth.Services;

using AuthService;

using FinanceChallenge.API.Auth.Application.Authentication.GetJwks;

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
}