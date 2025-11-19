namespace FinanceChallenge.Utility.OpenApiSpecFromProto.Tests.TestDoubles;

using System;
using System.Collections.Generic;
using System.IO.Abstractions;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FinanceChallenge.Utility.OpenApiSpecFromProto;

internal sealed class FakeProtoGenerator : ICommandRunner
{
    private readonly IFileSystem _fileSystem;
    private readonly List<ExecutedCommand> _commands = new();

    public FakeProtoGenerator(IFileSystem fileSystem)
    {
        _fileSystem = fileSystem;
    }

    public IReadOnlyList<ExecutedCommand> Commands => _commands;

    public IReadOnlyList<ExecutedCommand> OpenApiGenerationCommands =>
        _commands.Where(static command => command.Arguments.Contains("--openapiv2_out=", StringComparison.Ordinal)).ToList();

    public IReadOnlyList<ExecutedCommand> DescriptorSetCommands =>
        _commands.Where(static command => command.Arguments.Contains("--descriptor_set_out=", StringComparison.Ordinal)).ToList();

    public Func<ExecutedCommand, bool>? ShouldFail { get; set; }

    public Task RunAsync(string fileName, string arguments, CancellationToken cancellationToken)
    {
        var executedCommand = new ExecutedCommand(fileName, arguments);
        _commands.Add(executedCommand);

        if (ShouldFail?.Invoke(executedCommand) == true)
        {
            throw new InvalidOperationException("Command failure requested by test double.");
        }

        CreateSwaggerFileIfRequested(arguments);
        CreateDescriptorFileIfRequested(arguments);

        return Task.CompletedTask;
    }

    private void CreateSwaggerFileIfRequested(string arguments)
    {
        var openApiOutputDir = ExtractSwitchValue(arguments, "--openapiv2_out=");
        var protoFilePath = GetProtoFilePath(arguments);
        if (openApiOutputDir is null || protoFilePath is null)
        {
            return;
        }

        var swaggerFileName = _fileSystem.Path.GetFileNameWithoutExtension(protoFilePath) + ".swagger.json";
        var swaggerFilePath = _fileSystem.Path.Combine(openApiOutputDir, swaggerFileName);
        var swaggerDir = _fileSystem.Path.GetDirectoryName(swaggerFilePath);
        if (swaggerDir is not null)
        {
            _fileSystem.Directory.CreateDirectory(swaggerDir);
        }

        _fileSystem.File.WriteAllText(swaggerFilePath, "{\"paths\":{}}");
    }

    private void CreateDescriptorFileIfRequested(string arguments)
    {
        var descriptorSetPath = ExtractSwitchValue(arguments, "--descriptor_set_out=");
        if (descriptorSetPath is null)
        {
            return;
        }

        var descriptorDir = _fileSystem.Path.GetDirectoryName(descriptorSetPath);
        if (descriptorDir is not null)
        {
            _fileSystem.Directory.CreateDirectory(descriptorDir);
        }

        _fileSystem.File.WriteAllText(descriptorSetPath, string.Empty);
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

            if (!part.StartsWith("-", StringComparison.Ordinal))
            {
                return part;
            }
        }

        return null;
    }
}

internal sealed record ExecutedCommand(string FileName, string Arguments);


