namespace FinanceChallenge.API.Auth.Application.Abstractions.Services.JwkTokenService;

public interface IJwkInfo
{
    public string Exponent { get; init; }
    public string Modulus { get; init; }
}