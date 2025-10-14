namespace FinanceChallenge.API.Auth.Application.Authentication.GetJwks;

using CSharpFunctionalExtensions;

using FinanceChallenge.API.Auth.Application.Authentication.Common;
using FinanceChallenge.Application.Core.Abstractions.ErrorHandling;
using FinanceChallenge.Application.Core.Abstractions.Messaging;

public interface IGetJwksQueryHandler : IQueryHandler<GetJwksQuery, GetJwksResponse>;

internal sealed class GetJwksQueryHandler(JwkService jwkService) : IGetJwksQueryHandler
{
    public async Task<Result<GetJwksResponse, IError<DomainError>>> HandleAsync(GetJwksQuery query, CancellationToken cancellationToken)
    {
        var jwkInfo = await jwkService.GetJwkAsync();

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