# Build desde la raíz del repo: podman build -f src/services/EventService/EventService.Api/Dockerfile .
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY src/building-blocks/BuildingBlocks.Contracts/ ./building-blocks/BuildingBlocks.Contracts/
COPY src/building-blocks/BuildingBlocks.Shared/   ./building-blocks/BuildingBlocks.Shared/
COPY src/services/EventService/EventService.Domain/    ./services/EventService/EventService.Domain/
COPY src/services/EventService/EventService.Application/ ./services/EventService/EventService.Application/
COPY src/services/EventService/EventService.Infrastructure/ ./services/EventService/EventService.Infrastructure/
COPY src/services/EventService/EventService.Api/   ./services/EventService/EventService.Api/

WORKDIR /src/services/EventService/EventService.Api
RUN dotnet restore && dotnet publish -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "EventService.Api.dll"]
