# Project Specification: API Spec Generator Utility

## Project Name
**FinanceChallenge.Utility.OpenApiSpecFromProto**

## Project Goal
Automate generation of HTTP-friendly artifacts (OpenAPI specs and `.pb` descriptor sets) from the solution’s gRPC `.proto` contracts. The utility is packaged as a .NET worker that can run locally or inside a container to keep API documentation synchronized with protobuf definitions.

### Core Objectives
1. Copy required Google API annotation protos from NuGet packages into the project’s `Protos` tree.
2. Run `protoc` to emit OpenAPI v2 JSON files for every local proto.
3. Merge individual swagger fragments into a single `swagger.config.json`, then stamp runtime host metadata.
4. Produce descriptor set (`.pb`) files for each proto to support downstream tooling.
5. Provide repeatable execution via a background worker and Docker image so CI pipelines can invoke the generator non-interactively.

## Technology Stack

### Core Framework & Runtime
- **.NET 8 Worker Service** (`Microsoft.Extensions.Hosting` background service).
- **Newtonsoft.Json** for JSON merging and editing.

### Tooling & Dependencies
- **protoc** (available in container image `rvolosatovs/protoc`) for code generation.
- **Google.Api.CommonProtos** and **Grpc.Tools** NuGet packages as sources for Google annotations.
- **Docker** (multi-stage build producing self-contained AOT binary targeting `linux-musl-x64`).

## Prerequisites
- .NET 8 SDK installed locally (for direct execution outside Docker).
- Protobuf compiler (`protoc`) available on `PATH` if running outside the provided container.
- Environment variables:
  - `SERVICE_ADDRESS` (e.g., `api.local`).
  - `NUGET_PACKAGES` (e.g., `C:\Users\<user>\.nuget\packages` for Windows, `/home/.nuget/packages` in the Docker image).
- Source tree populated with proto contracts under `FinanceChallenge/Protos`.
- Docker Desktop (or compatible engine) if building/publishing via container workflows.

## Runtime Inputs & Configuration
- **Environment Variables**
  - `SERVICE_ADDRESS`: required, becomes the `host` field in `swagger.config.json`.
  - `NUGET_PACKAGES`: required, used to locate cached `google.api.commonprotos` and `grpc.tools` packages from which annotation protos are copied.
- **Directory Layout**
  - `Protos/`: local proto contracts.
  - `Protos/google/api`: target subfolder for copied Google annotations (`PLUGIN_DIR`).
  - `gen/openapiv2/`: location where OpenAPI fragments and merged `swagger.config.json` are written.
  - `gen/proto_pb/`: destination for `.pb` descriptor files.

## Processing Workflow
1. **Copy Google Annotation Files**
   - `CopyMainGoogleApiFilesToProtoDirectory` copies proto files from the latest `grpc.tools` package (`build/native/include`).
   - `CopyCommonApiGoogleProtoFilesToProtoDirectory` copies the latest `google.api.commonprotos` content.
   - Existing files are overwritten only when size or timestamp differs to avoid redundant work.
2. **Generate OpenAPI Fragments**
   - For each `.proto` in `Protos/`, runs `protoc -I=Protos -I=Protos/google/api --openapiv2_out=gen/openapiv2`.
   - Execution is performed through the internal `RunCommand` helper (synchronous `Process` invocation with stdout/stderr capture).
3. **Merge Swagger Files**
   - Scans `gen/openapiv2` for `*.json`, merges them with `JsonMergeSettings` (`MergeArrayHandling.Union`), and writes the consolidated file to `gen/openapiv2/swagger.config.json`.
4. **Update Swagger Host Metadata**
   - Sets `host`, clears `basePath`, and forces `schemes` to `["http"]` using the `SERVICE_ADDRESS` environment variable.
5. **Emit Descriptor Sets**
   - Runs `protoc` with `--descriptor_set_out` and `--include_imports` for each proto, producing `.pb` files in `gen/proto_pb`.
6. **Execution Orchestration**
   - `Worker` hosted service resolves `OpenApiSpecGenerator` from DI, executes it once, records tracing activity (future OpenTelemetry hook), and stops the host.

## Docker Image Behavior
- **Build Stage** (`mcr.microsoft.com/dotnet/sdk:8.0-alpine`):
  - Installs native build prerequisites (clang, binutils, musl headers, cmake).
  - Restores NuGet packages and publishes a self-contained, AOT-compiled binary for `linux-musl-x64`.
- **Publish Stage**: Generates final publish artifacts and lists contents for diagnostics.
- **Runtime Stage** (`rvolosatovs/protoc` base):
  - Copies published binary into `/app`.
  - Copies necessary NuGet package caches into `/home/.nuget/packages` so `NUGET_PACKAGES` resolves inside the container.
  - Entrypoint executes `/app/FinanceChallenge.Utility.OpenApiSpecFromProto`, which runs the worker and exits after generation.

## Testing & Validation Considerations
- **Unit Testing**: Current implementation is tightly coupled to the filesystem, `Process`, and environment variables; refactoring to inject abstractions (filesystem, command runner, configuration) is recommended for testability.
- **Integration Testing**: Use Testcontainers or Docker Compose to build the image, mount proto directories, and verify generated artifacts. Ensure `SERVICE_ADDRESS` and `NUGET_PACKAGES` are set before container execution.

## Error Handling & Logging
- Each `protoc` command is run via `RunCommand`; non-zero exit codes throw an exception after logging stderr.
- File copy operations log missing NuGet packages or source directories but continue execution, which aids diagnostics when container paths are misconfigured.
- Activity tracing hooks exist in `Worker` for future OpenTelemetry instrumentation (currently TODO for exception recording).

## Future Improvements
1. Introduce filesystem and process abstractions (e.g., `System.IO.Abstractions`, `CliWrap`) to enable deterministic unit tests.
2. Parameterize paths and environment access via options classes to simplify configuration.
3. Replace manual JSON merging with strongly typed OpenAPI models or dedicated merge tooling to catch schema mismatches.
4. Emit structured logs/metrics (OpenTelemetry) to observe generation duration and failures in CI/CD environments.

## Sample Commands
- **Restore & run locally (requires protoc installed)**
  - `dotnet restore FinanceChallenge.Utility.OpenApiSpecFromProto/FinanceChallenge.Utility.OpenApiSpecFromProto.csproj`
  - `set SERVICE_ADDRESS=api.local && set NUGET_PACKAGES=%USERPROFILE%\.nuget\packages && dotnet run --project FinanceChallenge.Utility.OpenApiSpecFromProto`
- **Build and publish Docker image**
  - `docker build -t finance-openapi-gen -f FinanceChallenge.Utility.OpenApiSpecFromProto/Dockerfile .`
- **Run published container**
  - `docker run --rm -e SERVICE_ADDRESS=api.local finance-openapi-gen`
- **Inspect generated artifacts (after local run)**
  - `dir FinanceChallenge/FinanceChallenge.Utility.OpenApiSpecFromProto/gen/openapiv2`
  - `dir FinanceChallenge/FinanceChallenge.Utility.OpenApiSpecFromProto/gen/proto_pb`


