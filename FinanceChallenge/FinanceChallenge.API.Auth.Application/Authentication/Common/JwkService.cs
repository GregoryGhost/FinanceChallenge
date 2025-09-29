namespace FinanceChallenge.API.Auth.Application.Authentication.Common;

using System.Security.Cryptography;

using Microsoft.IdentityModel.Tokens;

public class JwkService
{
    private readonly Lazy<Task<JwkInfo>> _jwkInfo;

    public JwkService()
    {
        _jwkInfo = new Lazy<Task<JwkInfo>>(() => Task.Run(async () => await InitJwkInfoAsync()));
    }

    public async Task<SigningCredentials> GetCredsAsync()
    {
        return (await _jwkInfo.Value).SigningCredentials;
    }

    public async Task<JwkInfo> GetJwkAsync()
    {
        return await _jwkInfo.Value;
    }

    private static async Task<JwkInfo> InitJwkInfoAsync()
    {
        var appDirectory = AppContext.BaseDirectory;
        var pemFilePath = Path.Combine(appDirectory, "certs", "aspnetapp.pem");
        var pem = await File.ReadAllTextAsync(pemFilePath);

        using var rsa = RSA.Create();
        rsa.ImportFromPem(pem.ToCharArray());
        var parameters = rsa.ExportParameters(true); //when it's false we will get only private key

        var rsaModulus = Base64UrlEncode(parameters.Modulus ?? throw new InvalidOperationException());
        var rsaExponent = Base64UrlEncode(parameters.Exponent ?? throw new InvalidOperationException());

        var creds = InitCreds(rsa);

        return new JwkInfo
        {
            Exponent = rsaExponent,
            Modulus = rsaModulus,
            SigningCredentials = creds
        };
    }

    private static string Base64UrlEncode(byte[] bytes)
    {
        return Convert.ToBase64String(bytes)
                      .TrimEnd('=')
                      .Replace('+', '-')
                      .Replace('/', '_');
    }

    private static SigningCredentials InitCreds(RSA rsa)
    {
        var creds = new SigningCredentials(
            new RsaSecurityKey(rsa),
            SecurityAlgorithms.RsaSha256
        );

        return creds;
    }

    public record JwkInfo
    {
        public string Exponent { get; init; }

        public string Modulus { get; init; }

        public SigningCredentials SigningCredentials { get; init; }
    }
}