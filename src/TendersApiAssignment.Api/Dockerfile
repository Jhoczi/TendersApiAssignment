FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["src/TendersApiAssignment.Api/TendersApiAssignment.Api.csproj", "src/TendersApiAssignment.Api/"]
COPY ["src/TendersApiAssignment.Application/TendersApiAssignment.Application.csproj", "src/TendersApiAssignment.Application/"]
COPY ["src/TendersApiAssignment.Domain/TendersApiAssignment.Domain.csproj", "src/TendersApiAssignment.Domain/"]
COPY ["src/TendersApiAssignment.Infrastructure/TendersApiAssignment.Infrastructure.csproj", "src/TendersApiAssignment.Infrastructure/"]
RUN dotnet restore "src/TendersApiAssignment.Api/TendersApiAssignment.Api.csproj"

COPY . .
WORKDIR "/src/src/TendersApiAssignment.Api"
RUN dotnet publish "./TendersApiAssignment.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "TendersApiAssignment.Api.dll"]
