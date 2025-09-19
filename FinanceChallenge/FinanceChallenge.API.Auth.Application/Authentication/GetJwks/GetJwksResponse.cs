namespace FinanceChallenge.API.Auth.Application.Authentication.GetJwks;

public record GetJwksResponse
{
    public required string KeyType { get; init; }
    public required string KeyId { get; init; }
    public required string KeyUse { get; init; }
    public required string CryptAlgorithm { get; init; }
    public required string CryptModulus { get; init; }
    public required string CryptExponent { get; init; }
}