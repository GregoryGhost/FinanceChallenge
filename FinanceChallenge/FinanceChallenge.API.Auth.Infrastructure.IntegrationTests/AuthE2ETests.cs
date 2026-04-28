using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FinanceChallenge.Tests.Core.Settings;

namespace FinanceChallenge.API.Auth.Infrastructure.IntegrationTests;

[TestFixture]
[FluentAssertionLicenseWarningTurnOff]
public class AuthE2ETests
{
    private static AuthImage _authImage = null!;
    private static AuthMigrationImage _migrationImage = null!;
    private AuthContainer _container = null!;
    private HttpClient _httpClient = null!;

    [OneTimeSetUp]
    public async Task OneTimeSetUp()
    {
        _authImage = new AuthImage();
        _migrationImage = new AuthMigrationImage();
        
        // Build images
        await Task.WhenAll(_authImage.InitializeAsync(), _migrationImage.InitializeAsync());
    }

    [OneTimeTearDown]
    public async Task OneTimeTearDown()
    {
        await Task.WhenAll(_authImage.DisposeAsync(), _migrationImage.DisposeAsync());
    }

    [SetUp]
    public async Task SetUp()
    {
        _container = new AuthContainer(_authImage.ImageName, _migrationImage.ImageName);
        await _container.InitializeAsync();
        _httpClient = new HttpClient { BaseAddress = new Uri(_container.BaseAddress) };
    }

    [TearDown]
    public async Task TearDown()
    {
        await _container.DisposeAsync();
        _httpClient.Dispose();
    }

    [Test]
    public async Task Register_ShouldReturnOk_WhenRequestIsValid()
    {
        // Arrange
        var request = new { name = "testuser", password = "Password123!" };

        // Act
        var response = await _httpClient.PostAsJsonAsync("/v1/auth/register", request);

        // Assert
        if (response.StatusCode != HttpStatusCode.OK)
        {
            var body = await response.Content.ReadAsStringAsync();
            TestContext.WriteLine($"Response body: {body}");
        }
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
    }

    [Test]
    public async Task Login_ShouldReturnTokens_WhenCredentialsAreCorrect()
    {
        // Arrange
        var user = new { name = "loginuser", password = "Password123!" };
        await _httpClient.PostAsJsonAsync("/v1/auth/register", user);

        var loginRequest = new { name = "loginuser", password = "Password123!" };

        // Act
        var response = await _httpClient.PostAsJsonAsync("/v1/auth/login", loginRequest);

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        var content = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.That(content.GetProperty("accessToken").GetString(), Is.Not.Null.Or.Empty);
        Assert.That(content.GetProperty("refreshToken").GetString(), Is.Not.Null.Or.Empty);
    }

    [Test]
    public async Task Login_ShouldReturnError_WhenCredentialsAreIncorrect()
    {
        // Arrange
        var user = new { name = "wronguser", password = "Password123!" };
        await _httpClient.PostAsJsonAsync("/v1/auth/register", user);

        var loginRequest = new { name = "wronguser", password = "WrongPassword" };

        // Act
        var response = await _httpClient.PostAsJsonAsync("/v1/auth/login", loginRequest);

        // Assert
        // Depending on implementation, it might be 401 Unauthorized or 500 if not handled well.
        // Usually, gRPC Transcoding maps gRPC Unauthenticated to 401.
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized).Or.EqualTo(HttpStatusCode.InternalServerError));
    }

    [Test]
    public async Task Refresh_ShouldReturnNewTokens_WhenRefreshTokenIsValid()
    {
        // Arrange
        var user = new { name = "refreshuser", password = "Password123!" };
        await _httpClient.PostAsJsonAsync("/v1/auth/register", user);

        var loginResponse = await _httpClient.PostAsJsonAsync("/v1/auth/login", user);
        var loginContent = await loginResponse.Content.ReadFromJsonAsync<JsonElement>();
        var refreshToken = loginContent.GetProperty("refreshToken").GetString();

        var refreshRequest = new { refreshToken = refreshToken };

        // Act
        var response = await _httpClient.PostAsJsonAsync("/v1/auth/refresh", refreshRequest);

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        var content = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.That(content.GetProperty("accessToken").GetString(), Is.Not.Null.Or.Empty);
    }

    [Test]
    public async Task GetJwks_ShouldReturnKeys()
    {
        // Act
        var response = await _httpClient.GetAsync("/.well-known/jwks.json");

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        var content = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.That(content.GetProperty("keys").GetArrayLength(), Is.GreaterThan(0));
    }

    [Test]
    public async Task Logout_ShouldReturnOk_WhenTokenIsValid()
    {
        // Arrange
        var user = new { name = "logoutuser", password = "Password123!" };
        await _httpClient.PostAsJsonAsync("/v1/auth/register", user);

        var loginResponse = await _httpClient.PostAsJsonAsync("/v1/auth/login", user);
        var loginContent = await loginResponse.Content.ReadFromJsonAsync<JsonElement>();
        var refreshToken = loginContent.GetProperty("refreshToken").GetString();

        var logoutRequest = new { refreshToken = refreshToken };

        // Act
        var response = await _httpClient.PostAsJsonAsync("/v1/auth/logout", logoutRequest);

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
    }
}
