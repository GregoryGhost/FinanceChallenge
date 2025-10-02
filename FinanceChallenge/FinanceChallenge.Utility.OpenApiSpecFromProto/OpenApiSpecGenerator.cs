namespace FinanceChallenge.Utility.OpenApiSpecFromProto;

using System.Diagnostics;

using Newtonsoft.Json.Linq;

internal sealed class OpenApiSpecGenerator
{
    private static string ServiceAddress => Environment.GetEnvironmentVariable("SERVICE_ADDRESS")
                                            ?? throw new Exception("Need to set SERVICE_ADDRESS");

    private const string PROTO_DIR = "/Protos";

    private const string PLUGIN_DIR = "/Protos/google/api";

    private const string OUTPUT_SWAGGER_JSON_FILEPATH = "/gen/openapiv2/swagger.config.json";

    public void GenerateOpenApiSpecFile()
    {
        ProcessProto2Swagger();
        MergeSwaggerFiles2One();
        UpdateSwaggerConfigWithServiceAddress();
    }

    private static void ProcessProto2Swagger()
    {
        var protoFiles = Directory.GetFiles(PROTO_DIR, "*.proto");
        foreach (var protoFile in protoFiles)
        {
            Console.WriteLine($"Processing proto_file: {protoFile}");
            RunCommand("protoc", $"-I={PROTO_DIR} -I={PLUGIN_DIR} --openapiv2_out={Path.GetDirectoryName(OUTPUT_SWAGGER_JSON_FILEPATH)} {protoFile}");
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
            merged.Merge(json, new JsonMergeSettings
            {
                MergeArrayHandling = MergeArrayHandling.Union
            });
        }

        File.WriteAllText(OUTPUT_SWAGGER_JSON_FILEPATH, merged.ToString());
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
            throw new Exception($"Command '{fileName} {arguments}' failed: {error}");

        if (!string.IsNullOrEmpty(output))
            Console.WriteLine(output);
    }
}