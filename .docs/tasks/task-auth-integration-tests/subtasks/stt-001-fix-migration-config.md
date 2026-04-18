# Subtask: Fix Migration Configuration

## Objective
Ensure migrations are correctly applied during test execution by specifying the migrations assembly in the `MigrationService`.

## Action
- [x] Update `AddDbContextWithEnvDbConnectionString` in `FinanceChallenge.Infrastructure.Core\Implementations\Extentions\DatabaseExtensions.cs` to accept an optional `Action<NpgsqlDbContextOptionsBuilder>`.
- [x] Update `FinanceChallenge.API.Auth.MigrationService\Program.cs` to use the new overload and specify `MigrationsAssembly(typeof(Program).Assembly.GetName().Name)`.
- [x] Verify that running `dotnet test` in `FinanceChallenge.API.Auth.Infrustructure.IntegrationTests` now results in successful migration application (no more "relation Users does not exist" errors).

## Verification
- [x] Run `dotnet test FinanceChallenge\FinanceChallenge.API.Auth.Infrustructure.IntegrationTests\FinanceChallenge.API.Auth.Infrustructure.IntegrationTests.csproj`.
