FROM mcr.microsoft.com/dotnet/runtime:10.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["src/TendersApiAssignment.Worker/TendersApiAssignment.Worker.csproj", "src/TendersApiAssignment.Worker/"]
COPY ["src/TendersApiAssignment.Application/TendersApiAssignment.Application.csproj", "src/TendersApiAssignment.Application/"]
COPY ["src/TendersApiAssignment.Domain/TendersApiAssignment.Domain.csproj", "src/TendersApiAssignment.Domain/"]
COPY ["src/TendersApiAssignment.Infrastructure/TendersApiAssignment.Infrastructure.csproj", "src/TendersApiAssignment.Infrastructure/"]
RUN dotnet restore "src/TendersApiAssignment.Worker/TendersApiAssignment.Worker.csproj"

COPY . .
WORKDIR "/src/src/TendersApiAssignment.Worker"
RUN dotnet publish "./TendersApiAssignment.Worker.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "TendersApiAssignment.Worker.dll"]
