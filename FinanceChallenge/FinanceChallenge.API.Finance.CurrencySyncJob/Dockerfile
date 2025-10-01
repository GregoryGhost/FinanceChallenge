FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["FinanceChallenge.API.Finance.CurrencySyncJob/FinanceChallenge.API.Finance.CurrencySyncJob.csproj", "FinanceChallenge.API.Finance.CurrencySyncJob/"]
RUN dotnet restore "FinanceChallenge.API.Finance.CurrencySyncJob/FinanceChallenge.API.Finance.CurrencySyncJob.csproj"
COPY . .
WORKDIR "/src/FinanceChallenge.API.Finance.CurrencySyncJob"
RUN dotnet build "FinanceChallenge.API.Finance.CurrencySyncJob.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "FinanceChallenge.API.Finance.CurrencySyncJob.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "FinanceChallenge.API.Finance.CurrencySyncJob.dll"]
