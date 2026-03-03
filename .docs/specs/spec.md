# Project Specification: FinanceChallenge

## Project Name
**FinanceChallenge**

## Project Goal
The goal of the FinanceChallenge project is to develop a modular backend service for managing currency exchange rates and user preferences. The system will automatically fetch daily currency rates from the Central Bank of Russia (CBR) and provide personalized currency rate information to authenticated users. The architecture will be based on Clean Architecture principles and will be implemented as a set of microservices communicating via gRPC.

### Core Objectives:
1.  Implement **Database Migration Console Projects** - a separate console .NET project for each microservice to manage database schema migrations.
2.  Develop a **Background Service** that fetches currency rates from `http://www.cbr.ru/scripts/XML_daily.asp` every hour and updates the database using a queuing mechanism (TicketQ with `TickerFunction` attribute).
3.  Create an **Auth Microservice** handling user registration, login, logout, and JWT token management.
4.  Create a **Finance Microservice** for retrieving currency rates, managing user favorite currencies, and providing personalized currency rate information.
5.  Secure the gRPC services using **JWT-based Authorization** with 7-day token expiration and refresh token mechanism.
6.  Implement an **Envoy Proxy API Gateway** to route requests to the appropriate microservices.
7.  Develop a suite of **Unit Tests** for the Auth and Finance services.
8.  Containerize the entire solution using **Docker and Docker Compose**.

## Technology Stack

### Core Framework & Runtime
- **.NET 8**
- **Docker & Docker Compose** (For containerization and orchestration)

### Data Access & ORM
- **Entity Framework Core 8.0.20**
- **Npgsql.EntityFrameworkCore.PostgreSQL 8.0.11** (PostgreSQL Provider)

### Architecture & Design
- **Clean Architecture**
- **CSharpFunctionalExtensions 3.6.0** (For `Result`/`UnitResult` monads for better error handling)
- **FluentValidation 12.0.0** (For input validation)

### Communication & APIs
- **gRPC** (Primary communication protocol for all inter-service and client-service communication)
- **Envoy Proxy** (As the API Gateway for request routing, load balancing, and gRPC-Web translation if needed)

### Background Services & Queuing
- **TicketQ 2.5.3** (For managing background currency synchronization tasks in the microservice)

### Security
- **JWT Bearer Tokens** (For authentication and authorization in gRPC calls)

### Testing
- **NUnit 3.14.0** (Testing framework)
- **FluentAssertions 8.7.1** (For readable test assertions)
- **Microsoft.EntityFrameworkCore.InMemory 8.0.21** (For in-memory database testing)
- **Test Naming Convention for handlers:** Use `Test<Scenario>Should<Expectation>` (e.g., `TestLoginUserShouldBeSuccess`) for test method names to keep expectations explicit and consistent.
- **Test Naming Convention for validators:** Follow the `Should<Outcome>When<Condition>` style used in `LoginUserValidationTests` (e.g., `ShouldHaveErrorWhenNameIsEmpty`, `ShouldNotHaveErrorWhenPasswordIsValid`) to keep validation intent readable.

---

## Detailed Specifications

### Database Architecture
- **Separate Databases per Microservice:** Each microservice (Auth and Finance) maintains its own PostgreSQL database instance.
- **Migration Projects:** Each microservice has a dedicated console .NET project for managing database schema migrations using Entity Framework Core migrations.

### Domain Models

#### Auth Microservice
- **User:**
  - `ExternalId` (Ulid) - Public identifier
  - `Id` (long) - Internal database ID
  - `Name` (string) - Username
  - `PasswordHash` (string) - Hashed password

- **RefreshToken:**
  - `Id` (long) - Primary key
  - `Token` (string) - Refresh token value
  - `UserId` (long) - Foreign key to User.Id
  - `ExpiresAt` (DateTime) - Token expiration time
  - `IsRevoked` (bool) - Revocation flag

#### Finance Microservice
- **Currency:**
  - `ExternalId` (Ulid) - Public identifier
  - `Id` (long) - Internal database ID
  - `Name` (string) - Currency name
  - `ProviderId` (string) - CBR provider identifier
  - `Rate` (decimal) - Exchange rate relative to ruble

- **FavoriteUserCurrency:**
  - `CurrencyId` (long) - Foreign key to Currency.Id
  - `UserId` (Ulid) - Foreign key to User.ExternalId (cross-service reference)

### gRPC Service Contracts

#### Auth Service (`auth.proto`)
- `RegisterUser` - Register a new user (requires: name, password)
- `Login` - Authenticate user and return access/refresh tokens
- `Logout` - Revoke refresh token
- `RefreshAccessToken` - Generate new access token using refresh token
- `GetJwks` - Retrieve JSON Web Key Set for JWT validation

#### Finance Service (`finance.proto`)
- `GetUserCurrencies` - Get user's favorite currencies
- `AddFavoriteCurrencyForUser` - Add currencies to user's favorites
- `RemoveUserCurrencies` - Remove currencies from user's favorites
- `GetCurrencies` - Get all available currencies
- `GetUserRates` - Get currency rates for user's favorite currencies

**Location:** gRPC contracts are defined in `Protos/APIs/` (service definitions) and `Protos/Common/` (shared types like `DecimalValue`).

### Background Service
- **Frequency:** Currency synchronization runs every hour
- **Implementation:** Uses TicketQ 2.5.3 library with `TickerFunction` attribute to schedule periodic execution
- **Source:** Fetches data from `http://www.cbr.ru/scripts/XML_daily.asp`

### JWT Authentication & Authorization
- **Access Token Expiration:** 7 days
- **Refresh Token Mechanism:** 
  - New refresh tokens are generated on refresh
  - New refresh token is linked to the previous refresh token version
  - Old refresh tokens are revoked when new ones are issued
- **Claims:** Defined in the `auth.proto` service contract
- **JWKS Endpoint:** Available at `/.well-known/jwks.json` for public key distribution

### Error Handling
- **Standard gRPC Error Codes:** All services use standard gRPC status codes and error responses for consistent error handling across the system.

---

### Notes & Clarifications

1.  **gRPC as Primary Protocol:** All communication between the client (e.g., a web frontend via gRPC-Web) and the API Gateway, and between the API Gateway and the microservices, will be done using gRPC. This provides strong contracts, high performance, and built-code generation.
2.  **Envoy as API Gateway:** Envoy Proxy is chosen for its robust support for gRPC, including routing, load balancing, and observability. It can also translate gRPC-Web requests from browsers to standard gRPC requests for the backend services.
3.  **Database Schema:** Each microservice maintains separate databases. The Auth microservice contains `User` and `RefreshToken` tables. The Finance microservice contains `Currency` and `FavoriteUserCurrency` (junction table) tables. The favorites functionality uses a many-to-many relationship between users (via `UserId` as Ulid) and currencies.
4.  **Currency Synchronization:** The background service in the finance microservice will use the **TicketQ 2.5.3** library with `TickerFunction` attribute to schedule hourly currency rate synchronization tasks, ensuring reliable and managed updates from the CBR source.
5.  **Containerization:** The entire solution, including the microservices, databases, and Envoy Gateway, will be defined and runnable via `docker-compose` for easy setup and development environment consistency.
6.  **User Registration:** Requires only `name` (username) and `password` fields as defined in the `RegisterUserRequest` message in `auth.proto`.