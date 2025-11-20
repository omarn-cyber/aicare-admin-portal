# AI-Care Platform Core - .NET 8 API Dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 5000
EXPOSE 5001

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files
COPY ["AICare.PlatformCore.sln", "./"]
COPY ["src/AICare.Domain/AICare.Domain.csproj", "src/AICare.Domain/"]
COPY ["src/AICare.Application/AICare.Application.csproj", "src/AICare.Application/"]
COPY ["src/AICare.Infrastructure/AICare.Infrastructure.csproj", "src/AICare.Infrastructure/"]
COPY ["src/AICare.API/AICare.API.csproj", "src/AICare.API/"]

# Restore dependencies
RUN dotnet restore "AICare.PlatformCore.sln"

# Copy all source files
COPY . .

# Build the application
WORKDIR "/src/src/AICare.API"
RUN dotnet build "AICare.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "AICare.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Set environment variables
ENV ASPNETCORE_URLS=http://+:5000
ENV ASPNETCORE_ENVIRONMENT=Production

ENTRYPOINT ["dotnet", "AICare.API.dll"]
