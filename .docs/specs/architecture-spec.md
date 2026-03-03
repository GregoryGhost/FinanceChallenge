# Architecture Specification

## 1. Architectural Principles
- **Pattern**: Clean Architecture.
- **Microservices**: Decoupled, modular microservices (Auth, Finance).
- **Communication**: gRPC as the primary protocol for inter-service and client-service communication.
- **Framework**: ASP.NET Core 8.
- **Database**: PostgreSQL (Code-First approach) with Entity Framework Core.

## 2. Communication & Routing

### 2.1 API Gateway
- **Envoy Proxy**: Serves as the API Gateway for request routing, load balancing, and gRPC-Web translation.
- **Routing**: Envoy routes gRPC calls to the appropriate backend microservices based on service contracts.

### 2.2 gRPC Standards
- **Contracts**: Defined in `Protos/` using Protobuf version 3.
- **Common Types**: Shared types (e.g., `DecimalValue`) are located in `Protos/Common/`.
- **Status Codes**: Services MUST use standard gRPC status codes for error reporting.

## 3. Database Architecture

### 3.1 Persistence Standards
- **Isolation**: Each microservice maintains its own independent PostgreSQL database instance.
- **Provider**: `Npgsql.EntityFrameworkCore.PostgreSQL`.
- **Migration Projects**: Each microservice MUST have a dedicated .NET console project for managing database schema migrations (EF Core Migrations).

## 4. Architectural Conventions

### 4.1 Feature-per-Folder Organization
The project strictly follows a **Feature-per-Folder** structure to ensure high cohesion and maintainability:
- **Application Layer**: Queries, Commands, their respective Handlers, and associated Validators must be co-located within a single folder named after the specific feature (e.g., `Journal/GetTree/`).
- **Test Layer**: Unit and validation tests must mirror this organizational structure, ensuring that tests for a specific feature are grouped together in a corresponding directory.

## 5. Background Processing
- **Scheduler**: **TicketQ 2.5.3** library.
- **Implementation**: Uses the `TickerFunction` attribute to schedule periodic (e.g., hourly) background tasks such as currency rate synchronization.

## 6. Cross-Cutting Concerns

### 6.1 Input Validation
- **Library**: **FluentValidation 12.0.0**.
- **Scope**: All incoming request messages in the Application layer MUST have corresponding validators.

### 6.2 Error Handling
- **Monads**: **CSharpFunctionalExtensions 3.6.0** (`Result`/`UnitResult`) MUST be used in Domain and Application layers for deterministic error handling.
- **Standardization**: Logic should avoid throwing exceptions for expected business failures, preferring the Result pattern.

### 6.3 Security
- **Authentication**: JWT Bearer Tokens.
- **Authorization**: gRPC services MUST implement JWT-based authorization.
- **Token Lifecycle**: Access tokens expire in 7 days; a refresh token mechanism with revocation MUST be implemented.
- **JWKS**: A JSON Web Key Set endpoint MUST be available for public key distribution.

## 7. Testing
- **NUnit 3.14.0** (Testing framework)
- **FluentAssertions 8.7.1** (For readable test assertions)
- **Microsoft.EntityFrameworkCore.InMemory 8.0.21** (For in-memory unit database testing)
- **Test Naming Convention for handlers**: Use `Test<Scenario>Should<Expectation>` (e.g., `TestLoginUserShouldBeSuccess`) for test method names to keep expectations explicit and consistent.
- **Test Naming Convention for validators**: Follow the `Should<Outcome>When<Condition>` style used in `LoginUserValidationTests` (e.g., `ShouldHaveErrorWhenNameIsEmpty`, `ShouldNotHaveErrorWhenPasswordIsValid`) to keep validation intent readable.

### 7.1 Integration Testing
- **In-Memory Integration**: Use `WebApplicationFactory` for testing services in isolation with real infrastructure abstractions.
- **Environment Isolation**: Use **Testcontainers.PostgreSql** to provide real database instances for integration tests.
- **HTTP Mocking**: Use **WireMock.Net** (running within the test process) to mock external HTTP dependencies like the CBR API.
- **Certificates**: Use the pre-defined `aspnetapp.pem` certificate from the repository for all JWT and JWKS related tests to ensure consistency.

### 7.2 End-to-End (E2E) Testing
- **Isolated Testing Circuit**: Deploy the full stack (Auth, Finance, Envoy, Databases) using `compose.testing.yaml`.
- **Gateway Validation**: Cross-service security (token validation) MUST be verified at the **Envoy Proxy** level using the `jwt_authn` filter.
- **Test Runner**: A dedicated containerized test runner should orchestrate the `Register -> Login -> Business Action` flow against the Envoy endpoint.

## 8. Infrastructure & Reliability

### 8.1 Health Checks
- The application MUST expose a standard health check endpoint at `/health`.
- The health check MUST verify connectivity to the primary database (PostgreSQL).
- This endpoint SHOULD be used by Docker Compose for service orchestration.

### 8.2 Docker Standards
- **Image Pinning**: All images in `compose.yaml` or `docker.testing.yaml` MUST be pinned to specific, immutable versions (e.g., `postgres:15-alpine`). The use of the `latest` tag is PROHIBITED to ensure environment reproducibility.
- **Resource Limits**: (Optional but recommended) Define CPU and memory limits for containers.
