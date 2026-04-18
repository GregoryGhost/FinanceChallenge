# Implementation Plan: Auth Service Integration Tests

Implement integration tests for the Auth microservice using `Testcontainers` (building from Dockerfile) to verify real JWT generation, the full authentication lifecycle, and JWKS distribution.

## Task Goals
- [x] Set up a base integration test fixture with `Testcontainers.PostgreSql`.
- [x] Implement Docker-based image building for `FinanceChallenge.API.Auth.Presentation` and `MigrationService`.
- [x] Verify real JWT generation.
- [x] Implement the full lifecycle test: Register -> Login -> Refresh -> Logout.
- [x] Verify the JWKS endpoint (`/.well-known/jwks.json`) returns keys matching the generated tokens.

## Subtasks

### 1. Test Infrastructure Setup
- **Objective**: Create a reusable base for integration tests.
- **Action**:
    - [x] Add necessary NuGet packages to `FinanceChallenge.API.Auth.Infrustructure.IntegrationTests`:
        - `Testcontainers.PostgreSql`
        - `Testcontainers`
    - [x] Create `AuthImage.cs` and `AuthMigrationImage.cs` to build images from local Dockerfiles.
    - [x] Create `AuthContainer.cs` to manage the lifecycle of Postgres, Migrations, and the Auth API.

### 2. JWT & JWKS Verification
- **Objective**: Ensure the crypto-plumbing works correctly.
- **Action**:
    - [x] Implement `GetJwks_ShouldReturnKeys` test.
    - [x] Implement `Login_ShouldReturnTokens_WhenCredentialsAreCorrect` test.
    - [x] Verify that the returned JWT tokens (Access/Refresh) are correctly structured and returned.

### 3. Authentication Lifecycle Tests
- **Objective**: Verify state management across multiple calls.
- **Action**:
    - [x] Implement `Register_ShouldReturnOk_WhenRequestIsValid`.
    - [x] Implement `Login_ShouldReturnTokens_WhenCredentialsAreCorrect`.
    - [x] Implement `Refresh_ShouldReturnNewTokens_WhenRefreshTokenIsValid`.
    - [x] Implement `Logout_ShouldReturnOk_WhenTokenIsValid`.

### 4. Fix Migration Configuration
- **Objective**: Ensure migrations are correctly applied during test execution by specifying the migrations assembly.
- **Action**:
    - [x] [Fix Migration Configuration](./subtasks/stt-001-fix-migration-config.md)

## Verification
- [x] Run all tests in `FinanceChallenge.API.Auth.Infrustructure.IntegrationTests`.
- [x] Audit the implementation and final report.
