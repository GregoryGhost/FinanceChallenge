using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Images;

namespace FinanceChallenge.API.Auth.Infrastructure.IntegrationTests;

public sealed class AuthMigrationImage
{
    private readonly IFutureDockerImage _image = new ImageFromDockerfileBuilder()
        .WithDockerfileDirectory(GetSolutionRoot())
        .WithDockerfile("FinanceChallenge.API.Auth.MigrationService/Dockerfile")
        .Build();

    public string ImageName => _image.FullName;

    public async Task InitializeAsync()
    {
        await _image.CreateAsync().ConfigureAwait(false);
    }

    public async Task DisposeAsync()
    {
        await _image.DeleteAsync().ConfigureAwait(false);
    }

    private static string GetSolutionRoot()
    {
        var directory = new DirectoryInfo(Directory.GetCurrentDirectory());
        while (directory != null && !directory.GetFiles("*.sln").Any())
        {
            directory = directory.Parent;
        }
        return directory?.FullName ?? throw new InvalidOperationException("Could not find solution root.");
    }
}
