# Implementation Plan: Verify and Improve Critical Test Scenarios [DONE]

This task involves verifying the proposed critical test scenarios and providing improvements based on the project's current state and architectural requirements.

## Task Goals
- [DONE] Verify existing coverage for Auth Integration scenarios.
- [DONE] Verify existing coverage for Cross-Service Integration scenarios.
- [DONE] Implement a configurable `BankService` to support mocking.
- [DONE] Set up a pre-defined test-only certificate for JWKS validation.
- [DONE] Draft a strategy for implementing the "Docker Isolated Circuit" with WireMock.Net.

## Subtasks

### 1. Verification of Proposed Scenarios [DONE]
- **Findings**:
    - **Auth**: `Application.Tests` use `FakeJwkTokenService`. Real `JwkService` (loading PEM certs) is now testable with the integrated test-only cert.
    - **Finance**: Security is delegated to Envoy Proxy (`jwt_authn` filter).
    - **CBR Sync**: `BankService` has been refactored to support configurable base URL.
- **Action**:
    - [DONE] Check `FinanceChallenge.API.Auth.Application.Tests` for JWT logic.
    - [DONE] Confirm if Register-Login-Refresh-Logout is tested as a sequence.
    - [DONE] Verify if Finance service currently has any tests validating Auth-issued tokens.

### 2. Infrastructure Improvements [DONE]
- **Objective**: Prepare the codebase for integration and E2E testing.
- **Action**:
    - [DONE] **Configurable Bank URL**: Refactor `BankService` to use `BankServiceOptions`.
    - [DONE] **Test Certificate**: Added `test-only.pem` to `Auth.Presentation/certs` and configured `.csproj` to copy it.
    - [DONE] **JWKS Endpoint Validation**: Confirmed `auth.proto` and `AuthenticationService` support the standard JWKS path via JSON transcoding.

### 3. Isolated Testing Circuit Strategy [DONE]
- **Objective**: Define the full-stack E2E environment based on user decisions.
- **Decisions**:
    - **Mocking**: Use `WireMock.Net` inside the test process for integration tests.
    - **Security**: Focus Cross-Service tests on **Envoy Proxy's** gateway validation.
    - **Certificates**: Use the pre-defined `test-only` certificate from the repository.
- **Action**:
    - [DONE] Draft strategy for `compose.testing.yaml`.

## Verification
- [DONE] Final report with verification results and improvement suggestions.
