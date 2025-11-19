namespace FinanceChallenge.Utility.OpenApiSpecFromProto;

using System.IO.Abstractions;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

internal sealed class OpenApiSpecGenerator
{
    private const string OUTPUT_SWAGGER_JSON_FILEPATH = "/gen/openapiv2/swagger.config.json";
    private const string OUTPUT_PB_FILEPATH = "/gen/proto_pb";
    private const string PLUGIN_DIR = "/Protos/google/api";
    private const string PROTO_DIR = "/Protos";

    private readonly IFileSystem _fileSystem;
    private readonly IPath _path;
    private readonly ICommandRunner _commandRunner;
    private readonly IEnvironmentVariableProvider _environment;

    public OpenApiSpecGenerator(
        IFileSystem fileSystem,
        ICommandRunner commandRunner,
        IEnvironmentVariableProvider environment)
    {
        _fileSystem = fileSystem;
        _path = fileSystem.Path;
        _commandRunner = commandRunner;
        _environment = environment;
    }

    public async Task GenerateOpenApiSpecFileAsync(CancellationToken cancellationToken)
    {
        CopyGoogleAnnotationsToProtoDirectory();
        await ProcessProto2SwaggerAsync(cancellationToken).ConfigureAwait(false);
        MergeSwaggerFiles2One();
        UpdateSwaggerConfigWithServiceAddress();
        await ProcessPbProtoFilesAsync(cancellationToken).ConfigureAwait(false);
    }

    private void CopyGoogleAnnotationsToProtoDirectory()
    {
        Console.WriteLine("Starting copy google annotations...");

        CopyMainGoogleApiFilesToProtoDirectory();
        CopyCommonApiGoogleProtoFilesToProtoDirectory();

        Console.WriteLine("Finished copy google annotations");
    }

    private void CopyCommonApiGoogleProtoFilesToProtoDirectory()
    {
        var nugetPackagesPath = GetRequiredEnvironmentVariable("NUGET_PACKAGES");
        var nugetPath = _path.Combine(nugetPackagesPath, "google.api.commonprotos");

        if (!_fileSystem.Directory.Exists(nugetPath))
        {
            Console.WriteLine($"NuGet package not found at {nugetPath}");
            return;
        }

        var versions = _fileSystem.Directory.GetDirectories(nugetPath);
        if (versions.Length == 0)
        {
            Console.WriteLine("No google.api.commonprotos versions found.");
            return;
        }

        var latestVersionDir = versions.OrderBy(v => v, StringComparer.Ordinal).Last();
        var sourceDir = _path.Combine(latestVersionDir, "content", "protos");

        if (!_fileSystem.Directory.Exists(sourceDir))
        {
            Console.WriteLine($"Source directory not found: {sourceDir}");
            return;
        }

        foreach (var sourceFile in _fileSystem.Directory.GetFiles(sourceDir, "*.proto", SearchOption.AllDirectories))
        {
            var relativePath = _path.GetRelativePath(sourceDir, sourceFile);
            var destFile = _path.Combine(PROTO_DIR, relativePath);
            var destinationDir = _path.GetDirectoryName(destFile);
            if (destinationDir is null)
                continue;

            _fileSystem.Directory.CreateDirectory(destinationDir);

            if (_fileSystem.File.Exists(destFile))
            {
                var srcInfo = _fileSystem.FileInfo.New(sourceFile);
                var dstInfo = _fileSystem.FileInfo.New(destFile);

                var isFileChanged = srcInfo.Length == dstInfo.Length &&
                                    srcInfo.LastWriteTimeUtc == dstInfo.LastWriteTimeUtc;
                if (isFileChanged)
                    continue;
            }

            _fileSystem.File.Copy(sourceFile, destFile, true);
            Console.WriteLine($"Copied: {sourceFile} -> {destFile}");
        }
    }

    private void CopyMainGoogleApiFilesToProtoDirectory()
    {
        var nugetPackagesPath = GetRequiredEnvironmentVariable("NUGET_PACKAGES");
        var nugetPath = _path.Combine(nugetPackagesPath, "grpc.tools");

        if (!_fileSystem.Directory.Exists(nugetPath))
        {
            Console.WriteLine($"NuGet package not found at {nugetPath}");
            return;
        }

        var versions = _fileSystem.Directory.GetDirectories(nugetPath);
        if (versions.Length == 0)
        {
            Console.WriteLine("No grpc.tools versions found.");
            return;
        }

        var latestVersionDir = versions.OrderBy(v => v, StringComparer.Ordinal).Last();
        var sourceDir = _path.Combine(latestVersionDir, "build", "native", "include");

        if (!_fileSystem.Directory.Exists(sourceDir))
        {
            Console.WriteLine($"Source directory not found: {sourceDir}");
            return;
        }

        foreach (var sourceFile in _fileSystem.Directory.GetFiles(sourceDir, "*.proto", SearchOption.AllDirectories))
        {
            var relativePath = _path.GetRelativePath(sourceDir, sourceFile);
            var destFile = _path.Combine(PROTO_DIR, relativePath);
            var destinationDir = _path.GetDirectoryName(destFile);
            if (destinationDir is null)
                continue;

            _fileSystem.Directory.CreateDirectory(destinationDir);

            if (_fileSystem.File.Exists(destFile))
            {
                var srcInfo = _fileSystem.FileInfo.New(sourceFile);
                var dstInfo = _fileSystem.FileInfo.New(destFile);

                var isFileChanged = srcInfo.Length == dstInfo.Length &&
                                    srcInfo.LastWriteTimeUtc == dstInfo.LastWriteTimeUtc;
                if (isFileChanged)
                    continue;
            }

            _fileSystem.File.Copy(sourceFile, destFile, true);
            Console.WriteLine($"Copied: {sourceFile} -> {destFile}");
        }
    }

    private void MergeSwaggerFiles2One()
    {
        var dir = _path.GetDirectoryName(OUTPUT_SWAGGER_JSON_FILEPATH)
                  ?? throw new InvalidOperationException("Unable to determine swagger directory.");

        _fileSystem.Directory.CreateDirectory(dir);
        var jsonFiles = _fileSystem.Directory.GetFiles(dir, "*.json");

        var merged = new JObject();
        foreach (var file in jsonFiles)
        {
            var json = JObject.Parse(_fileSystem.File.ReadAllText(file));
            merged.Merge(
                json,
                new JsonMergeSettings
                {
                    MergeArrayHandling = MergeArrayHandling.Union
                });
        }

        _fileSystem.File.WriteAllText(OUTPUT_SWAGGER_JSON_FILEPATH, merged.ToString());
    }

    private async Task ProcessPbProtoFilesAsync(CancellationToken cancellationToken)
    {
        if (!_fileSystem.Directory.Exists(PROTO_DIR))
        {
            Console.WriteLine($"Proto directory not found: {PROTO_DIR}");
            return;
        }

        var protoFiles = _fileSystem.Directory.GetFiles(PROTO_DIR, "*.proto");

        Console.WriteLine("Processing proto files to pb proto files");

        _fileSystem.Directory.CreateDirectory(OUTPUT_PB_FILEPATH);

        foreach (var protoFile in protoFiles)
        {
            Console.WriteLine($"Processing proto_file: {protoFile}");

            var protoPbFileName = _path.GetFileNameWithoutExtension(protoFile) + ".pb";
            var protoPbFilePath = _path.Combine(OUTPUT_PB_FILEPATH, protoPbFileName);
            Console.WriteLine($"Writing descriptor set to: {protoPbFilePath}");

            var arguments =
                $"-I={PROTO_DIR} -I={PLUGIN_DIR} {protoFile} --descriptor_set_out={protoPbFilePath} --include_imports";
            await _commandRunner.RunAsync("protoc", arguments, cancellationToken).ConfigureAwait(false);

            Console.WriteLine($"Descriptor set written: {protoPbFilePath}");
        }
    }

    private async Task ProcessProto2SwaggerAsync(CancellationToken cancellationToken)
    {
        if (!_fileSystem.Directory.Exists(PROTO_DIR))
        {
            Console.WriteLine($"Proto directory not found: {PROTO_DIR}");
            return;
        }

        var protoFiles = _fileSystem.Directory.GetFiles(PROTO_DIR, "*.proto");
        var swaggerDirectory = _path.GetDirectoryName(OUTPUT_SWAGGER_JSON_FILEPATH)
                               ?? throw new InvalidOperationException("Unable to determine swagger directory.");
        _fileSystem.Directory.CreateDirectory(swaggerDirectory);

        foreach (var protoFile in protoFiles)
        {
            Console.WriteLine($"Processing proto_file: {protoFile}");

            var arguments =
                $"-I={PROTO_DIR} -I={PLUGIN_DIR} --openapiv2_out={swaggerDirectory} {protoFile}";
            await _commandRunner.RunAsync("protoc", arguments, cancellationToken).ConfigureAwait(false);
        }
    }

    private void UpdateSwaggerConfigWithServiceAddress()
    {
        var serviceAddress = GetRequiredEnvironmentVariable("SERVICE_ADDRESS");
        var json = JObject.Parse(_fileSystem.File.ReadAllText(OUTPUT_SWAGGER_JSON_FILEPATH));

        json["host"] = serviceAddress;
        json["basePath"] = "";
        json["schemes"] = new JArray("http");

        _fileSystem.File.WriteAllText(OUTPUT_SWAGGER_JSON_FILEPATH, json.ToString());
        Console.WriteLine($"Swagger JSON generated: {OUTPUT_SWAGGER_JSON_FILEPATH}");
    }

    private string GetRequiredEnvironmentVariable(string name)
    {
        var value = _environment.GetEnvironmentVariable(name);
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException($"Need to set {name}");
        }

        return value;
    }
}

