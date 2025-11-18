namespace FinanceChallenge.Utility.OpenApiSpecFromProto.Tests.TestDoubles;

using System.Collections.Generic;
using System.IO.Abstractions;
using System.Threading;
using System.Threading.Tasks;
using FinanceChallenge.Utility.OpenApiSpecFromProto;

internal sealed class FakeCommandRunner : ICommandRunner
{
    private readonly IFileSystem _fileSystem;
    private readonly List<ExecutedCommand> _commands = new();

    public FakeCommandRunner(IFileSystem fileSystem)
    {
        _fileSystem = fileSystem;
    }

    public IReadOnlyList<ExecutedCommand> Commands => _commands;

    public Func<string, string, bool>? ShouldFail { get; set; }

    public Task RunAsync(string fileName, string arguments, CancellationToken cancellationToken)
    {
        _commands.Add(new ExecutedCommand(fileName, arguments));

        if (ShouldFail?.Invoke(fileName, arguments) == true)
        {
            throw new InvalidOperationException("Command failure requested by test double.");
        }

        var protoFilePath = GetProtoFilePath(arguments);

        var openApiOutputDir = ExtractSwitchValue(arguments, "--openapiv2_out=");
        if (openApiOutputDir is not null && protoFilePath is not null)
        {
            var swaggerFileName = _fileSystem.Path.GetFileNameWithoutExtension(protoFilePath) + ".swagger.json";
            var swaggerFilePath = _fileSystem.Path.Combine(openApiOutputDir, swaggerFileName);
            var swaggerDir = _fileSystem.Path.GetDirectoryName(swaggerFilePath);
            if (swaggerDir is not null)
            {
                _fileSystem.Directory.CreateDirectory(swaggerDir);
            }

            _fileSystem.File.WriteAllText(swaggerFilePath, "{\"paths\":{}}");
        }

        var descriptorSetPath = ExtractSwitchValue(arguments, "--descriptor_set_out=");
        if (descriptorSetPath is not null)
        {
            var descriptorDir = _fileSystem.Path.GetDirectoryName(descriptorSetPath);
            if (descriptorDir is not null)
            {
                _fileSystem.Directory.CreateDirectory(descriptorDir);
            }

            _fileSystem.File.WriteAllText(descriptorSetPath, string.Empty);
        }

        return Task.CompletedTask;
    }

    private static string? ExtractSwitchValue(string arguments, string switchPrefix)
    {
        var parts = arguments.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        foreach (var part in parts)
        {
            if (part.StartsWith(switchPrefix, StringComparison.Ordinal))
            {
                return part[switchPrefix.Length..];
            }
        }

        return null;
    }

    private static string? GetProtoFilePath(string arguments)
    {
        var parts = arguments.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        for (var i = parts.Length - 1; i >= 0; i--)
        {
            var part = parts[i];
            if (!part.StartsWith("-"))
            {
                return part;
            }
        }

        return null;
    }
}

internal sealed record ExecutedCommand(string FileName, string Arguments);


