# Build desde la raíz del repo: podman build -f src/services/NotificationService/NotificationService.Worker/Dockerfile .
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY src/building-blocks/BuildingBlocks.Contracts/ ./building-blocks/BuildingBlocks.Contracts/
COPY src/services/NotificationService/NotificationService.Application/ ./services/NotificationService/NotificationService.Application/
COPY src/services/NotificationService/NotificationService.Infrastructure/ ./services/NotificationService/NotificationService.Infrastructure/
COPY src/services/NotificationService/NotificationService.Worker/ ./services/NotificationService/NotificationService.Worker/

WORKDIR /src/services/NotificationService/NotificationService.Worker
RUN dotnet restore && dotnet publish -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "NotificationService.Worker.dll"]
