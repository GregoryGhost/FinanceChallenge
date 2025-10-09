FROM mcr.microsoft.com/dotnet/sdk:8.0-alpine AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
RUN apk add clang binutils musl-dev build-base zlib-static
RUN apk add cmake
COPY ["FinanceChallenge.Utility.OpenApiSpecFromProto/FinanceChallenge.Utility.OpenApiSpecFromProto.csproj", "FinanceChallenge.Utility.OpenApiSpecFromProto/"]
RUN dotnet restore --runtime linux-musl-x64 "FinanceChallenge.Utility.OpenApiSpecFromProto/FinanceChallenge.Utility.OpenApiSpecFromProto.csproj"
COPY . .
WORKDIR "/src/FinanceChallenge.Utility.OpenApiSpecFromProto"
RUN dotnet build --runtime linux-musl-x64 "FinanceChallenge.Utility.OpenApiSpecFromProto.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "FinanceChallenge.Utility.OpenApiSpecFromProto.csproj" -c $BUILD_CONFIGURATION -o /app/publish  \
    -p:UseAppHost=true  \
    -r linux-musl-x64 -p:PublishAot=true   \
    -p:SelfContained=true 

RUN ls -laR /app/publish

FROM rvolosatovs/protoc AS final
WORKDIR /app
COPY --from=publish /app/publish/FinanceChallenge.Utility.OpenApiSpecFromProto /app/
ENV NUGET_PACKAGES=/home/.nuget/packages
USER root
COPY --from=build /root/.nuget/packages/google.api.commonprotos $NUGET_PACKAGES/google.api.commonprotos
COPY --from=build /root/.nuget/packages/grpc.tools $NUGET_PACKAGES/grpc.tools
#USER daemon

ENTRYPOINT ["/app/FinanceChallenge.Utility.OpenApiSpecFromProto"]
