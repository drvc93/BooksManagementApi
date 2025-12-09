# Multi-stage Dockerfile for Books Management API

# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files
COPY BooksManagementApi.sln ./
COPY BooksManagementApi/BooksManagementApi.csproj BooksManagementApi/
COPY BooksManagementApi.Tests/BooksManagementApi.Tests.csproj BooksManagementApi.Tests/

# Restore dependencies
RUN dotnet restore BooksManagementApi.sln

# Copy all source code
COPY . .

# Build the project
WORKDIR /src/BooksManagementApi
RUN dotnet build -c Release -o /app/build

# Stage 2: Publish
FROM build AS publish
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

# Stage 3: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Copy published files from publish stage
COPY --from=publish /app/publish .

# Expose port
EXPOSE 8080
EXPOSE 8081

# Set environment variables
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

# Run the application
ENTRYPOINT ["dotnet", "BooksManagementApi.dll"]
