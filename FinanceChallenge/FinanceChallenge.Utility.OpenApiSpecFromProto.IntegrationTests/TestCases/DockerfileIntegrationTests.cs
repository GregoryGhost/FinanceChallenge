namespace FinanceChallenge.Utility.OpenApiSpecFromProto.IntegrationTests.TestCases;

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;
using FinanceChallenge.Tests.Core.Settings;

[TestFixture]
[FluentAssertionLicenseWarningTurnOff]
public class DockerfileIntegrationTests
{
    private const string ImageName = "financechallenge/openapi-spec-generator:test";

    [Test]
    public async Task TestDockerImageShouldGenerateSpecsSuccessfully()
    {
        var solutionRoot = GetSolutionRoot();

        // Build image from Dockerfile
        var imageBuilder = new ImageFromDockerfileBuilder()
            .WithName(ImageName)
            .WithDockerfileDirectory(solutionRoot)
            .WithDockerfile("FinanceChallenge.Utility.OpenApiSpecFromProto/Dockerfile")
            .Build();

        await imageBuilder.CreateAsync();

        // Run container with tmpfs mounts and minimal proto setup
        await using var container = new ContainerBuilder()
            .WithImage(ImageName)
            .WithEnvironment("SERVICE_ADDRESS", "api.local")
            .WithTmpfsMount("/Protos")
            .WithTmpfsMount("/gen")
            .WithEntrypoint("/bin/sh", "-c")
            .WithCommand(
                "set -e; " +
                "mkdir -p /Protos /gen/openapiv2 /gen/proto_pb; " +
                "cat <<'EOF' > /Protos/dummy.proto\n" +
                "syntax = \"proto3\";\n" +
                "package test;\n" +
                "option go_package = \"github.com/example/test\";\n" +
                "message Dummy { string id = 1; }\n" +
                "EOF\n" +
                "/app/FinanceChallenge.Utility.OpenApiSpecFromProto; exit $?")
            .Build();

        await container.StartAsync();
        await WaitForContainerExitAsync(container);

        var exitCode = await container.GetExitCodeAsync();
        exitCode.Should().Be(0);

        var logs = await container.GetLogsAsync();
        logs.Stdout.Should().Contain("Processing proto files to pb proto files");
    }

    [Test]
    public async Task TestDockerImageShouldFailWhenServiceAddressIsMissing()
    {
        var solutionRoot = GetSolutionRoot();

        var imageBuilder = new ImageFromDockerfileBuilder()
            .WithName(ImageName)
            .WithDockerfileDirectory(solutionRoot)
            .WithDockerfile("FinanceChallenge.Utility.OpenApiSpecFromProto/Dockerfile")
            .Build();

        await imageBuilder.CreateAsync();

        await using var container = new ContainerBuilder()
            .WithImage(ImageName)
            .WithTmpfsMount("/Protos")
            .WithTmpfsMount("/gen")
            .WithEntrypoint("/bin/sh", "-c")
            .WithCommand(
                "set -e; unset SERVICE_ADDRESS; " +
                "mkdir -p /Protos /gen/openapiv2 /gen/proto_pb; " +
                "cat <<'EOF' > /Protos/dummy.proto\n" +
                "syntax = \"proto3\";\n" +
                "package test;\n" +
                "option go_package = \"github.com/example/test\";\n" +
                "message Dummy { string id = 1; }\n" +
                "EOF\n" +
                "/app/FinanceChallenge.Utility.OpenApiSpecFromProto; exit $?")
            .Build();

        await container.StartAsync();
        await WaitForContainerExitAsync(container);

        var logs = await container.GetLogsAsync();
        logs.Stdout.Should().Contain("Need to set SERVICE_ADDRESS");
    }

    private static string GetSolutionRoot()
    {
        // Assumes test project is in FinanceChallenge/FinanceChallenge.Utility.OpenApiSpecFromProto.IntegrationTests
        var current = Directory.GetCurrentDirectory();
        var directory = new DirectoryInfo(current);

        while (directory is not null && !directory.GetFiles("*.sln").Any())
        {
            directory = directory.Parent;
        }

        if (directory is null)
        {
            throw new InvalidOperationException("Solution root with .sln file could not be found.");
        }

        return directory.FullName;
    }

    private static async Task WaitForContainerExitAsync(IContainer container)
    {
        using var cts = new CancellationTokenSource(TimeSpan.FromMinutes(1));
        while (!cts.IsCancellationRequested)
        {
            var exitCode = await container.GetExitCodeAsync(cts.Token);
            if (exitCode != -1)
            {
                return;
            }
            await Task.Delay(TimeSpan.FromMilliseconds(200), cts.Token);
        }
        throw new TimeoutException("Container did not exit within the allotted time.");
    }
}


