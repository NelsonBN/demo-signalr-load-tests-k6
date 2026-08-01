FROM mcr.microsoft.com/dotnet/aspnet:10.0.10-alpine3.23-amd64 AS base-env

WORKDIR /app
EXPOSE 8090

HEALTHCHECK --interval=10s \
            --timeout=5s \
            --start-period=3s \
            --retries=5 \
    CMD wget --quiet --tries=1 --spider http://localhost:8090/healthz || exit 1

USER app
ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_HTTP_PORTS=8090


FROM mcr.microsoft.com/dotnet/sdk:10.0.302-alpine3.23-amd64 AS build-env

WORKDIR /src

COPY ./src/Demo.NativeWebsockets/*.csproj ./Demo.NativeWebsockets/
RUN dotnet restore ./Demo.NativeWebsockets/*.csproj --runtime linux-musl-x64

COPY ./src/Demo.NativeWebsockets/ ./Demo.NativeWebsockets/
RUN dotnet build -c Release ./Demo.NativeWebsockets/*.csproj --runtime linux-musl-x64

RUN dotnet publish ./Demo.NativeWebsockets/*.csproj \
    -c Release \
    --runtime linux-musl-x64 \
    --no-build \
    --no-restore \
    -o /publish


FROM base-env AS run-env

COPY --from=build-env /publish .

ENTRYPOINT ["dotnet", "Demo.NativeWebsockets.dll"]
