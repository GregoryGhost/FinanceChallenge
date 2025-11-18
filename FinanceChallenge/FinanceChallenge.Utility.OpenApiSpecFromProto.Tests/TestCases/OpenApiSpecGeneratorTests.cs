namespace FinanceChallenge.Utility.OpenApiSpecFromProto.Tests.TestCases;

using System.Collections.Generic;
using System.IO.Abstractions.TestingHelpers;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FinanceChallenge.Utility.OpenApiSpecFromProto.Tests.TestDoubles;
using Newtonsoft.Json.Linq;

[TestFixture]
public class OpenApiSpecGeneratorTests
{
    private string? _originalServiceAddress;
    private string? _originalNugetPackages;

    [SetUp]
    public void SetUp()
    {
        _originalServiceAddress = Environment.GetEnvironmentVariable("SERVICE_ADDRESS");
        _originalNugetPackages = Environment.GetEnvironmentVariable("NUGET_PACKAGES");

        Environment.SetEnvironmentVariable("SERVICE_ADDRESS", "api.test");
        Environment.SetEnvironmentVariable("NUGET_PACKAGES", @"C:\packages");
    }

    [TearDown]
    public void TearDown()
    {
        Environment.SetEnvironmentVariable("SERVICE_ADDRESS", _originalServiceAddress);
        Environment.SetEnvironmentVariable("NUGET_PACKAGES", _originalNugetPackages);
    }

    [Test]
    public async Task GenerateOpenApiSpecFileAsync_ShouldInvokeProtocForAllProtos()
    {
        var fileSystem = CreateFileSystem("currency.proto", "user.proto");
        var commandRunner = new FakeCommandRunner(fileSystem);
        var sut = new OpenApiSpecGenerator(fileSystem, commandRunner);

        await sut.GenerateOpenApiSpecFileAsync(CancellationToken.None);

        Assert.That(commandRunner.Commands.Count(c => c.Arguments.Contains("--openapiv2_out=", StringComparison.Ordinal)), Is.EqualTo(2));
        Assert.That(commandRunner.Commands.Count(c => c.Arguments.Contains("--descriptor_set_out=", StringComparison.Ordinal)), Is.EqualTo(2));

        var swaggerPath = @"C:\gen\openapiv2\swagger.config.json";
        Assert.That(fileSystem.File.Exists(swaggerPath), Is.True);

        var json = JObject.Parse(fileSystem.File.ReadAllText(swaggerPath));
        Assert.That((string?)json["host"], Is.EqualTo("api.test"));
    }

    [Test]
    public void GenerateOpenApiSpecFileAsync_ShouldThrowWhenServiceAddressMissing()
    {
        Environment.SetEnvironmentVariable("SERVICE_ADDRESS", null);

        var fileSystem = CreateFileSystem("currency.proto");
        var commandRunner = new FakeCommandRunner(fileSystem);
        var sut = new OpenApiSpecGenerator(fileSystem, commandRunner);

        Assert.ThrowsAsync<InvalidOperationException>(() => sut.GenerateOpenApiSpecFileAsync(CancellationToken.None));
    }

    [Test]
    public void GenerateOpenApiSpecFileAsync_ShouldPropagateCommandFailures()
    {
        var fileSystem = CreateFileSystem("currency.proto");
        var commandRunner = new FakeCommandRunner(fileSystem)
        {
            ShouldFail = (_, args) => args.Contains("--openapiv2_out=", StringComparison.Ordinal)
        };
        var sut = new OpenApiSpecGenerator(fileSystem, commandRunner);

        Assert.ThrowsAsync<InvalidOperationException>(() => sut.GenerateOpenApiSpecFileAsync(CancellationToken.None));
    }

    private static MockFileSystem CreateFileSystem(params string[] protoFiles)
    {
        var files = new Dictionary<string, MockFileData>
        {
            { @"C:\packages\grpc.tools\1.0.0\build\native\include\google\api\annotations.proto", new MockFileData(string.Empty) },
            { @"C:\packages\google.api.commonprotos\1.0.0\content\protos\google\api\http.proto", new MockFileData(string.Empty) }
        };

        foreach (var proto in protoFiles)
        {
            files[$@"C:\Protos\{proto}"] = new MockFileData("syntax = \"proto3\"; package test;");
        }

        var fileSystem = new MockFileSystem(files, @"C:\");
        fileSystem.AddDirectory(@"C:\gen");
        return fileSystem;
    }
}


