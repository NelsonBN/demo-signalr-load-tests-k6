FROM mcr.microsoft.com/dotnet/aspnet:10.0.10-alpine3.23-amd64 AS base-env

WORKDIR /app
EXPOSE 8080

HEALTHCHECK --interval=10s \
            --timeout=5s \
            --start-period=3s \
            --retries=5 \
    CMD wget --quiet --tries=1 --spider http://localhost:8080/healthz || exit 1

USER app
ENV ASPNETCORE_ENVIRONMENT=Production


FROM mcr.microsoft.com/dotnet/sdk:10.0.302-alpine3.23-amd64 AS build-env

WORKDIR /src

COPY ./src/Demo.Api/*.csproj ./Demo.Api/
RUN dotnet restore ./Demo.Api/*.csproj --runtime linux-musl-x64

COPY ./src/Demo.Api/ ./Demo.Api/
RUN dotnet build -c Release ./Demo.Api/*.csproj --runtime linux-musl-x64

RUN dotnet publish ./Demo.Api/*.csproj \
    -c Release \
    --runtime linux-musl-x64 \
    --no-build \
    --no-restore \
    -o /publish


FROM base-env AS run-env

COPY --from=build-env /publish .

ENTRYPOINT ["dotnet", "Demo.Api.dll"]
