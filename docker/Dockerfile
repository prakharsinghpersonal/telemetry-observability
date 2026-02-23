FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY src/TelemetryService/*.csproj ./TelemetryService/
RUN dotnet restore TelemetryService/TelemetryService.csproj

COPY src/TelemetryService/ ./TelemetryService/
RUN dotnet publish TelemetryService/TelemetryService.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "TelemetryService.dll"]
