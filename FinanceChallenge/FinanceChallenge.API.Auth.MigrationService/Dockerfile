FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["FinanceChallenge.API.Auth.MigrationService/FinanceChallenge.API.Auth.MigrationService.csproj", "FinanceChallenge.API.Auth.MigrationService/"]
COPY ["FinanceChallenge.API.Auth.Infrastructure/FinanceChallenge.API.Auth.Infrastructure.csproj", "FinanceChallenge.API.Auth.Infrastructure/"]
COPY ["FinanceChallenge.API.Auth.Domain/FinanceChallenge.API.Auth.Domain.csproj", "FinanceChallenge.API.Auth.Domain/"]
COPY ["FinanceChallenge.API.Auth.Application/FinanceChallenge.API.Auth.Application.csproj", "FinanceChallenge.API.Auth.Application/"]
COPY ["FinanceChallenge.Application.Core/FinanceChallenge.Application.Core.csproj", "FinanceChallenge.Application.Core/"]
COPY ["FinanceChallenge.Infrastructure.Core/FinanceChallenge.Infrastructure.Core.csproj", "FinanceChallenge.Infrastructure.Core/"]
COPY ["FinanceChallenge.Core.Protos/FinanceChallenge.Core.Protos.csproj", "FinanceChallenge.Core.Protos/"]
RUN dotnet restore "FinanceChallenge.API.Auth.MigrationService/FinanceChallenge.API.Auth.MigrationService.csproj"
COPY . .
WORKDIR "/src/FinanceChallenge.API.Auth.MigrationService"
RUN dotnet build "FinanceChallenge.API.Auth.MigrationService.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "FinanceChallenge.API.Auth.MigrationService.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "FinanceChallenge.API.Auth.MigrationService.dll"]
