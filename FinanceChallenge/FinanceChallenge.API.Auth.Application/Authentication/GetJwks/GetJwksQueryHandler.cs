namespace FinanceChallenge.API.Auth.Application.Authentication.GetJwks;

using CSharpFunctionalExtensions;

using FinanceChallenge.API.Auth.Application.Abstractions.Services.JwkTokenService;
using FinanceChallenge.Application.Core.Abstractions.ErrorHandling;
using FinanceChallenge.Application.Core.Abstractions.Messaging;

public interface IGetJwksQueryHandler : IQueryHandler<GetJwksQuery, GetJwksResponse>;

internal sealed class GetJwksQueryHandler(IJwkTokenService jwkTokenService) : IGetJwksQueryHandler
{
    public async Task<Result<GetJwksResponse, IError<DomainError>>> HandleAsync(GetJwksQuery query, CancellationToken cancellationToken)
    {
        var jwkInfo = await jwkTokenService.GetJwkAsync();

        return new GetJwksResponse
        {
            KeyType = "RSA",
            KeyId = "my-key-id",
            KeyUse = "sig",
            CryptAlgorithm = "RS256",
            CryptModulus = jwkInfo.Modulus,
            CryptExponent = jwkInfo.Exponent
        };
    }
}