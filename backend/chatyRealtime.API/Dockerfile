# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copy backend projects
COPY backend/ ./backend/

# Restore dependencies
RUN dotnet restore backend/chatyRealtime.API/chatyRealtime.API.csproj

# Publish API
RUN dotnet publish backend/chatyRealtime.API/chatyRealtime.API.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

ENV ASPNETCORE_HTTP_PORTS=8080

EXPOSE 8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "chatyRealtime.API.dll"]