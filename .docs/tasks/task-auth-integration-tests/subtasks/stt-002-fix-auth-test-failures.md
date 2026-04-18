# Subtask: Fix Auth Service Integration Test Failures

## Objective
Address the remaining integration test failures in the Auth service after the database migration fix.

## Failure Description
Following the successful application of migrations, several tests in `FinanceChallenge.API.Auth.Infrustructure.IntegrationTests` continue to fail with the following symptoms:

- **`Login_ShouldReturnTokens_WhenCredentialsAreCorrect`**: Fails with `InternalServerError`.
- **`Logout_ShouldReturnOk_WhenTokenIsValid`**: Fails with `System.Collections.Generic.KeyNotFoundException: The given key was not present in the dictionary` when attempting to access token properties in the JSON response (at `AuthE2ETests.cs:line 144`).
- **`Refresh_ShouldReturnNewTokens_WhenRefreshTokenIsValid`**: Fails with `System.Collections.Generic.KeyNotFoundException` (at `AuthE2ETests.cs:line 110`).

The failures appear to be related to token generation logic within the Auth service's infrastructure layer.

## Action
- [x] Identify and fix the cause of the `InternalServerError` during the login process.
- [x] Ensure that the `Logout` and `Refresh` endpoints return the expected JSON structure containing the required token properties.
- [x] Verify that all 6 tests in the Auth service integration test suite pass.

## Verification
- [x] Run `dotnet test FinanceChallenge\FinanceChallenge.API.Auth.Infrustructure.IntegrationTests\FinanceChallenge.API.Auth.Infrustructure.IntegrationTests.csproj`.
- [x] Confirm all 6 tests are successful.
