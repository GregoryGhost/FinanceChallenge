namespace FinanceChallenge.API.Auth.Infrastructure.Services;

using System.Security.Cryptography;

using FinanceChallenge.API.Auth.Application.Abstractions.Services.JwkTokenService;

using Microsoft.IdentityModel.Tokens;

public class JwkService
{
    private JwkInfo? _cachedJwkInfo;
    private readonly SemaphoreSlim _lock = new(1, 1);

    public async Task<SigningCredentials> GetCredsAsync()
    {
        return (await GetJwkAsync()).SigningCredentials;
    }

    public async Task<JwkInfo> GetJwkAsync()
    {
        if (_cachedJwkInfo != null) return _cachedJwkInfo;

        await _lock.WaitAsync();
        try
        {
            if (_cachedJwkInfo != null) return _cachedJwkInfo;
            _cachedJwkInfo = await InitJwkInfoAsync();
            return _cachedJwkInfo;
        }
        finally
        {
            _lock.Release();
        }
    }

    private static async Task<JwkInfo> InitJwkInfoAsync()
    {
        try
        {
            if (Environment.GetEnvironmentVariable("INTEGRATION_TEST_DUMMY_KEY") == "true")
            {
                using var rsaDummy = RSA.Create(2048);
                var paramsDummy = rsaDummy.ExportParameters(true);
                return new JwkInfo
                {
                    Exponent = Base64UrlEncode(paramsDummy.Exponent!),
                    Modulus = Base64UrlEncode(paramsDummy.Modulus!),
                    SigningCredentials = InitCreds(rsaDummy)
                };
            }

            var appDirectory = AppContext.BaseDirectory;
            var pathsToTry = new[]
            {
                Path.Combine(appDirectory, "certs", "test-only.pem"),
                Path.Combine(appDirectory, "certs", "aspnetapp.pem"),
                Path.Combine(appDirectory, "..", "..", "..", "..", "FinanceChallenge.API.Auth.Presentation", "certs", "test-only.pem"),
                Path.Combine(appDirectory, "..", "..", "..", "..", "FinanceChallenge.API.Auth.Presentation", "certs", "aspnetapp.pem")
            };

            string? pemFilePath = null;
            foreach (var path in pathsToTry)
            {
                if (File.Exists(path))
                {
                    pemFilePath = path;
                    break;
                }
            }
            
            if (pemFilePath == null)
            {
                throw new FileNotFoundException($"Certificate file not found. Tried paths: {string.Join(", ", pathsToTry)}");
            }

            var pem = await File.ReadAllTextAsync(pemFilePath);

            using var rsa = RSA.Create();
            rsa.ImportFromPem(pem.ToCharArray());
            var parameters = rsa.ExportParameters(true);

            var rsaModulus = Base64UrlEncode(parameters.Modulus ?? throw new InvalidOperationException("Modulus is null"));
            var rsaExponent = Base64UrlEncode(parameters.Exponent ?? throw new InvalidOperationException("Exponent is null"));

            var creds = InitCreds(rsa);

            return new JwkInfo
            {
                Exponent = rsaExponent,
                Modulus = rsaModulus,
                SigningCredentials = creds
            };
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to initialize JwkService: {ex.Message}", ex);
        }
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

    public record JwkInfo: IJwkInfo
    {
        public string Exponent { get; init; } = null!;

        public string Modulus { get; init; } = null!;

        public SigningCredentials SigningCredentials { get; init; } = null!;
    }
}
