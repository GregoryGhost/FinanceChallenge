using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;
using DotNet.Testcontainers.Networks;
using Testcontainers.PostgreSql;

namespace FinanceChallenge.API.Auth.Infrastructure.IntegrationTests;

public sealed class AuthContainer
{
    private readonly INetwork _network;
    private readonly PostgreSqlContainer _dbContainer;
    private readonly IContainer _authContainer;
    private readonly string _migrationImageName;

    public AuthContainer(string authImageName, string migrationImageName)
    {
        _network = new NetworkBuilder().Build();
        _migrationImageName = migrationImageName;

        _dbContainer = new PostgreSqlBuilder()
            .WithImage("postgres:18.2-alpine3.23")
            .WithNetwork(_network)
            .WithNetworkAliases("auth-db")
            .WithDatabase("auth")
            .WithUsername("postgres")
            .WithPassword("password")
            .Build();

        _authContainer = new ContainerBuilder()
            .WithImage(authImageName)
            .WithNetwork(_network)
            .WithEnvironment("DB_CONNECTION_STRING", "Host=auth-db;Port=5432;Database=auth;Username=postgres;Password=password")
            .WithEnvironment("ASPNETCORE_URLS", "http://+:8080")
            .WithEnvironment("ASPNETCORE_ENVIRONMENT", "Development")
            .WithPortBinding(8080, true)
            .WithWaitStrategy(Wait.ForUnixContainer().UntilHttpRequestIsSucceeded(r => r.ForPort(8080).ForPath("/health")))
            .WithOutputConsumer(Consume.RedirectStdoutAndStderrToConsole())
            .Build();
    }

    public async Task InitializeAsync()
    {
        await _network.CreateAsync().ConfigureAwait(false);
        await _dbContainer.StartAsync().ConfigureAwait(false);

        // Run migrations
        var migrationContainer = new ContainerBuilder()
            .WithImage(_migrationImageName)
            .WithNetwork(_network)
            .WithEnvironment("DB_CONNECTION_STRING", "Host=auth-db;Port=5432;Database=auth;Username=postgres;Password=password")
            .WithEnvironment("ASPNETCORE_ENVIRONMENT", "Development")
            .WithOutputConsumer(Consume.RedirectStdoutAndStderrToConsole())
            .Build();

        await migrationContainer.StartAsync().ConfigureAwait(false);
        
        // Wait for migration to complete (StopApplication is called in Worker)
        long exitCode = await migrationContainer.GetExitCodeAsync().ConfigureAwait(false);
        if (exitCode != 0)
        {
            throw new Exception($"Migration failed with exit code {exitCode}");
        }

        await _authContainer.StartAsync().ConfigureAwait(false);
    }

    public async Task DisposeAsync()
    {
        await _authContainer.DisposeAsync().ConfigureAwait(false);
        await _dbContainer.DisposeAsync().ConfigureAwait(false);
        await _network.DisposeAsync().ConfigureAwait(false);
    }

    public string BaseAddress => 
        new UriBuilder("http", _authContainer.Hostname, _authContainer.GetMappedPublicPort(8080)).ToString();
}
