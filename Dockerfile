FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /app

COPY ["GarageManagementSystem.Api/GarageManagementSystem.Api.csproj", "GarageManagementSystem.Api/"]
COPY ["GarageManagementSystem.Application/GarageManagementSystem.Application.csproj", "GarageManagementSystem.Application/"]
COPY ["GarageManagementSystem.Domain/GarageManagementSystem.Domain.csproj", "GarageManagementSystem.Domain/"]
COPY ["GarageManagementSystem.Infrastructure/GarageManagementSystem.Infrastructure.csproj", "GarageManagementSystem.Infrastructure/"]

RUN dotnet restore "GarageManagementSystem.Api/GarageManagementSystem.Api.csproj"

COPY . .

RUN dotnet publish "GarageManagementSystem.Api/GarageManagementSystem.Api.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*

COPY --from=build /app/publish .

EXPOSE 8080

ENTRYPOINT ["dotnet", "GarageManagementSystem.Api.dll"]