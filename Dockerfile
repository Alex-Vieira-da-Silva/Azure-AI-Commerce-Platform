# ==========================================
# STAGE 1 - BUILD
# ==========================================

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copy project files
COPY ["src/AICommerce.Domain/AICommerce.Domain.csproj", "src/AICommerce.Domain/"]
COPY ["src/AICommerce.Application/AICommerce.Application.csproj", "src/AICommerce.Application/"]
COPY ["src/AICommerce.Infrastructure/AICommerce.Infrastructure.csproj", "src/AICommerce.Infrastructure/"]
COPY ["src/AICommerce.API/AICommerce.API.csproj", "src/AICommerce.API/"]

# Restore dependencies
RUN dotnet restore "src/AICommerce.API/AICommerce.API.csproj"

# Copy source code
COPY src/ ./src/

# Publish application
RUN dotnet publish "src/AICommerce.API/AICommerce.API.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

# ==========================================
# STAGE 2 - RUNTIME
# ==========================================

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime

WORKDIR /app

# Configure HTTP
ENV ASPNETCORE_URLS=http://+:8080

EXPOSE 8080

# Copy published application
COPY --from=build /app/publish .

# Run as non-root user
USER $APP_UID

# Start API
ENTRYPOINT ["dotnet", "AICommerce.API.dll"]