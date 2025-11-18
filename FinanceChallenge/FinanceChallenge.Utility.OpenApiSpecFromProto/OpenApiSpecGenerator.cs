namespace FinanceChallenge.Utility.OpenApiSpecFromProto;

using System.Diagnostics;

using Newtonsoft.Json.Linq;

internal sealed class OpenApiSpecGenerator
{
    private const string OUTPUT_SWAGGER_JSON_FILEPATH = "/gen/openapiv2/swagger.config.json";
    
    private const string OUTPUT_PB_FILEPATH = "/gen/proto_pb";

    private const string PLUGIN_DIR = "/Protos/google/api";

    private const string PROTO_DIR = "/Protos";

    private static string ServiceAddress => Environment.GetEnvironmentVariable("SERVICE_ADDRESS")
                                            ?? throw new Exception("Need to set SERVICE_ADDRESS");

    public void GenerateOpenApiSpecFile()
    {
        CopyGoogleAnnotationsToProtoDirectory();
        ProcessProto2Swagger();
        MergeSwaggerFiles2One();
        UpdateSwaggerConfigWithServiceAddress();

        ProcessPbProtoFiles();
    }

    private static void CopyGoogleAnnotationsToProtoDirectory()
    {
        Console.WriteLine("Starting copy google annotations...");

        CopyMainGoogleApiFilesToProtoDirectory();
        CopyCommonApiGoogleProtoFilesToProtoDirectory();

        Console.WriteLine("Finished copy google annotations");
    }

    private static void CopyCommonApiGoogleProtoFilesToProtoDirectory()
    {
        var nugetPackagesPath = Environment.GetEnvironmentVariable("NUGET_PACKAGES") ?? throw new Exception("Need to set NUGET_PACKAGES");
        var nugetPath = Path.Combine(nugetPackagesPath, "google.api.commonprotos");;

        if (!Directory.Exists(nugetPath))
        {
            Console.WriteLine($"NuGet package not found at {nugetPath}");
        }

        // We take the latest (maximum) version of the package
        var versions = Directory.GetDirectories(nugetPath);
        if (versions.Length == 0)
        {
            Console.WriteLine("No google.api.commonprotos versions found.");
        }

        var latestVersionDir = versions[^1]; // ^1 = the last package version
        var sourceDir = Path.Combine(latestVersionDir, "content", "protos");

        if (!Directory.Exists(sourceDir))
        {
            Console.WriteLine($"Source directory not found: {sourceDir}");
        }

        foreach (var sourceFile in Directory.GetFiles(sourceDir, "*.proto", SearchOption.AllDirectories))
        {
            var relativePath = Path.GetRelativePath(sourceDir, sourceFile);
            var destFile = Path.Combine(PROTO_DIR, relativePath);

            Directory.CreateDirectory(Path.GetDirectoryName(destFile)!);

            if (File.Exists(destFile))
            {
                var srcInfo = new FileInfo(sourceFile);
                var dstInfo = new FileInfo(destFile);

                var isFileChanged = srcInfo.Length == dstInfo.Length &&
                                    srcInfo.LastWriteTimeUtc == dstInfo.LastWriteTimeUtc;
                if (isFileChanged)
                    continue;
            }

            File.Copy(sourceFile, destFile, true);
            Console.WriteLine($"Copied: {sourceFile} -> {destFile}");
        }
    }

    private static void CopyMainGoogleApiFilesToProtoDirectory()
    {
        var nugetPackagesPath = Environment.GetEnvironmentVariable("NUGET_PACKAGES") ?? throw new Exception("Need to set NUGET_PACKAGES");
        var nugetPath = Path.Combine(nugetPackagesPath, "grpc.tools");;

        if (!Directory.Exists(nugetPath))
        {
            Console.WriteLine($"NuGet package not found at {nugetPath}");
        }

        // We take the latest (maximum) version of the package
        var versions = Directory.GetDirectories(nugetPath);
        if (versions.Length == 0)
        {
            Console.WriteLine("No google.api.commonprotos versions found.");
        }

        var latestVersionDir = versions[^1]; // ^1 = the last package version
        var sourceDir = Path.Combine(latestVersionDir, "build", "native", "include");

        if (!Directory.Exists(sourceDir))
        {
            Console.WriteLine($"Source directory not found: {sourceDir}");
        }

        foreach (var sourceFile in Directory.GetFiles(sourceDir, "*.proto", SearchOption.AllDirectories))
        {
            var relativePath = Path.GetRelativePath(sourceDir, sourceFile);
            var destFile = Path.Combine(PROTO_DIR, relativePath);

            Directory.CreateDirectory(Path.GetDirectoryName(destFile)!);

            if (File.Exists(destFile))
            {
                var srcInfo = new FileInfo(sourceFile);
                var dstInfo = new FileInfo(destFile);

                var isFileChanged = srcInfo.Length == dstInfo.Length &&
                                    srcInfo.LastWriteTimeUtc == dstInfo.LastWriteTimeUtc;
                if (isFileChanged)
                    continue;
            }

            File.Copy(sourceFile, destFile, true);
            Console.WriteLine($"Copied: {sourceFile} -> {destFile}");
        }
    }
    
    private static void MergeSwaggerFiles2One()
    {
        var dir = Path.GetDirectoryName(OUTPUT_SWAGGER_JSON_FILEPATH)!;
        var jsonFiles = Directory.GetFiles(dir, "*.json");

        var merged = new JObject();
        foreach (var file in jsonFiles)
        {
            var json = JObject.Parse(File.ReadAllText(file));
            merged.Merge(
                json,
                new JsonMergeSettings
                {
                    MergeArrayHandling = MergeArrayHandling.Union
                });
        }

        File.WriteAllText(OUTPUT_SWAGGER_JSON_FILEPATH, merged.ToString());
    }

    private static void ProcessPbProtoFiles()
    {
        var protoFiles = Directory.GetFiles(PROTO_DIR, "*.proto");
        
        Console.WriteLine("Processing proto files to pb proto files");
        
        // Ensure output directory exists
        Directory.CreateDirectory(OUTPUT_PB_FILEPATH);
        
        foreach (var protoFile in protoFiles)
        {
            Console.WriteLine($"Processing proto_file: {protoFile}");
            
            var protoPbFileName = Path.GetFileNameWithoutExtension(protoFile) + ".pb";
            var protoPbFilePath = Path.Combine(OUTPUT_PB_FILEPATH, protoPbFileName);
            Console.WriteLine($"Writing descriptor set to: {protoPbFilePath}");
            RunCommand(
                "protoc",
                $"-I={PROTO_DIR} -I={PLUGIN_DIR} {protoFile} --descriptor_set_out={protoPbFilePath} --include_imports");
            Console.WriteLine($"Descriptor set written: {protoPbFilePath}");
        }
    }

    private static void ProcessProto2Swagger()
    {
        var protoFiles = Directory.GetFiles(PROTO_DIR, "*.proto");
        foreach (var protoFile in protoFiles)
        {
            Console.WriteLine($"Processing proto_file: {protoFile}");
            RunCommand(
                "protoc",
                $"-I={PROTO_DIR} -I={PLUGIN_DIR} --openapiv2_out={Path.GetDirectoryName(OUTPUT_SWAGGER_JSON_FILEPATH)} {protoFile}");
        }
    }

    private static void RunCommand(string fileName, string arguments)
    {
        var process = new Process
        {
            StartInfo = new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = arguments,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            }
        };

        process.Start();
        var output = process.StandardOutput.ReadToEnd();
        var error = process.StandardError.ReadToEnd();
        process.WaitForExit();

        if (process.ExitCode != 0)
        {
            Console.WriteLine($"Command failed with exit code {process.ExitCode}");
            Console.WriteLine($"Error output: {error}");
            throw new Exception($"Command '{fileName} {arguments}' failed: {error}");
        }

        if (!string.IsNullOrEmpty(output))
            Console.WriteLine(output);
        
        if (!string.IsNullOrEmpty(error))
            Console.WriteLine($"Warning: {error}");
    }

    private static void UpdateSwaggerConfigWithServiceAddress()
    {
        var json = JObject.Parse(File.ReadAllText(OUTPUT_SWAGGER_JSON_FILEPATH));

        json["host"] = ServiceAddress;
        json["basePath"] = "";
        json["schemes"] = new JArray("http");

        File.WriteAllText(OUTPUT_SWAGGER_JSON_FILEPATH, json.ToString());
        Console.WriteLine($"Swagger JSON generated: {OUTPUT_SWAGGER_JSON_FILEPATH}");
    }
}