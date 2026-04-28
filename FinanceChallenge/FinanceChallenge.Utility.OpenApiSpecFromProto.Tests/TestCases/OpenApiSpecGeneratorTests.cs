namespace FinanceChallenge.Utility.OpenApiSpecFromProto.Tests.TestCases;

using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Abstractions;
using System.IO.Abstractions.TestingHelpers;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FinanceChallenge.Tests.Core.Settings;
using FinanceChallenge.Utility.OpenApiSpecFromProto;
using FinanceChallenge.Utility.OpenApiSpecFromProto.Tests.TestDoubles;
using FluentAssertions;
using Newtonsoft.Json.Linq;

[TestFixture]
[FluentAssertionLicenseWarningTurnOff]
public class OpenApiSpecGeneratorTests
{
    private const string ServiceAddress = "api.test";
    private const string NugetPackages = @"C:\packages";

    private TestEnvironmentVariableProvider _environment = null!;

    [SetUp]
    public void SetUp()
    {
        _environment = new TestEnvironmentVariableProvider();
        _environment.Set("SERVICE_ADDRESS", ServiceAddress);
        _environment.Set("NUGET_PACKAGES", NugetPackages);
    }

    [Test]
    public async Task GenerateOpenApiSpecFileAsync_InvokesProtocCommandsForEachProto()
    {
        var fileSystem = CreateFileSystem(new[] { "currency.proto", "user.proto" });
        var commandRunner = new FakeProtoGenerator(fileSystem);
        var sut = CreateSut(fileSystem, commandRunner);

        await sut.GenerateOpenApiSpecFileAsync(CancellationToken.None);

        var expectedSwaggerDirectory = Path.GetDirectoryName("/gen/openapiv2/swagger.config.json")
                                       ?? throw new InvalidOperationException("Unable to determine swagger directory for test.");

        Assert.That(commandRunner.OpenApiGenerationCommands, Has.Count.EqualTo(2));
        Assert.That(commandRunner.DescriptorSetCommands, Has.Count.EqualTo(2));
        Assert.That(commandRunner.OpenApiGenerationCommands.All(c => c.FileName == "protoc"), Is.True);
        Assert.That(commandRunner.OpenApiGenerationCommands.All(c => c.Arguments.Contains($"--openapiv2_out={expectedSwaggerDirectory}", StringComparison.Ordinal)), Is.True);

        var swaggerPath = @"C:\gen\openapiv2\swagger.config.json";
        Assert.That(fileSystem.File.Exists(swaggerPath), Is.True);

        var json = JObject.Parse(fileSystem.File.ReadAllText(swaggerPath));
        Assert.That((string?)json["host"], Is.EqualTo(ServiceAddress));
        "test".Should().NotBeNullOrEmpty();
    }

    [Test]
    public async Task GenerateOpenApiSpecFileAsync_UsesLatestNugetVersionsForGoogleAnnotations()
    {
        var fileSystem = CreateFileSystem(new[] { "currency.proto" }, includeMultipleVersions: true);
        var commandRunner = new FakeProtoGenerator(fileSystem);
        var sut = CreateSut(fileSystem, commandRunner);

        await sut.GenerateOpenApiSpecFileAsync(CancellationToken.None);

        var annotationsPath = @"C:\Protos\google\api\annotations.proto";
        var httpPath = @"C:\Protos\google\api\http.proto";

        Assert.That(fileSystem.File.ReadAllText(annotationsPath), Is.EqualTo("latest-grpc"));
        Assert.That(fileSystem.File.ReadAllText(httpPath), Is.EqualTo("latest-common"));
    }

    [Test]
    public void GenerateOpenApiSpecFileAsync_ThrowsWhenServiceAddressMissing()
    {
        _environment.Set("SERVICE_ADDRESS", null);

        var fileSystem = CreateFileSystem(new[] { "currency.proto" });
        var commandRunner = new FakeProtoGenerator(fileSystem);
        var sut = CreateSut(fileSystem, commandRunner);

        Assert.ThrowsAsync<InvalidOperationException>(() => sut.GenerateOpenApiSpecFileAsync(CancellationToken.None));
    }

    [Test]
    public void GenerateOpenApiSpecFileAsync_ThrowsWhenNugetPackagesMissing()
    {
        _environment.Set("NUGET_PACKAGES", null);

        var fileSystem = CreateFileSystem(new[] { "currency.proto" });
        var commandRunner = new FakeProtoGenerator(fileSystem);
        var sut = CreateSut(fileSystem, commandRunner);

        Assert.ThrowsAsync<InvalidOperationException>(() => sut.GenerateOpenApiSpecFileAsync(CancellationToken.None));
    }

    [Test]
    public void GenerateOpenApiSpecFileAsync_PropagatesCommandFailures()
    {
        var fileSystem = CreateFileSystem(new[] { "currency.proto" });
        var commandRunner = new FakeProtoGenerator(fileSystem)
        {
            ShouldFail = command => command.Arguments.Contains("--openapiv2_out=", StringComparison.Ordinal)
        };
        var sut = CreateSut(fileSystem, commandRunner);

        Assert.ThrowsAsync<InvalidOperationException>(() => sut.GenerateOpenApiSpecFileAsync(CancellationToken.None));
    }

    [Test]
    public async Task GenerateOpenApiSpecFileAsync_SkipsProtocWhenNoProtoFilesPresent()
    {
        var fileSystem = CreateFileSystem(Array.Empty<string>());
        var commandRunner = new FakeProtoGenerator(fileSystem);
        var sut = CreateSut(fileSystem, commandRunner);

        await sut.GenerateOpenApiSpecFileAsync(CancellationToken.None);

        Assert.That(commandRunner.Commands, Is.Empty);
        Assert.That(fileSystem.File.Exists(@"C:\gen\openapiv2\swagger.config.json"), Is.True);
    }

    private OpenApiSpecGenerator CreateSut(IFileSystem fileSystem, FakeProtoGenerator commandRunner)
    {
        return new OpenApiSpecGenerator(fileSystem, commandRunner, _environment);
    }

    private static MockFileSystem CreateFileSystem(IEnumerable<string> protoFiles, bool includeMultipleVersions = false)
    {
        var files = new Dictionary<string, MockFileData>();
        AddGrpcTools(files, includeMultipleVersions);
        AddGoogleCommonProtos(files, includeMultipleVersions);

        foreach (var proto in protoFiles)
        {
            files[$@"C:\Protos\{proto}"] = new MockFileData("syntax = \"proto3\"; package test;");
        }

        var fileSystem = new MockFileSystem(files, @"C:\");
        fileSystem.AddDirectory(@"C:\gen");
        fileSystem.AddDirectory(@"C:\Protos");
        return fileSystem;
    }

    private static void AddGrpcTools(IDictionary<string, MockFileData> files, bool includeMultipleVersions)
    {
        var versions = includeMultipleVersions
            ? new (string Version, string Content)[] { ("1.0.0", "old-grpc"), ("2.0.0", "latest-grpc") }
            : new (string Version, string Content)[] { ("1.0.0", "latest-grpc") };

        foreach (var (version, content) in versions)
        {
            files[$@"{NugetPackages}\grpc.tools\{version}\build\native\include\google\api\annotations.proto"] = new MockFileData(content);
        }
    }

    private static void AddGoogleCommonProtos(IDictionary<string, MockFileData> files, bool includeMultipleVersions)
    {
        var versions = includeMultipleVersions
            ? new (string Version, string Content)[] { ("1.0.0", "old-common"), ("2.0.0", "latest-common") }
            : new (string Version, string Content)[] { ("1.0.0", "latest-common") };

        foreach (var (version, content) in versions)
        {
            files[$@"{NugetPackages}\google.api.commonprotos\{version}\content\protos\google\api\http.proto"] = new MockFileData(content);
        }
    }
}

