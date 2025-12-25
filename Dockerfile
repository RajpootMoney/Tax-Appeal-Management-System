# Use the official .NET 8 SDK image for building
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files
COPY *.sln .
COPY TaxAppealPlatform.Presentation/*.csproj TaxAppealPlatform.Presentation/
COPY TaxAppealPlatform.Application/*.csproj TaxAppealPlatform.Application/
COPY TaxAppealPlatform.Domain/*.csproj TaxAppealPlatform.Domain/
COPY TaxAppealPlatform.Infrastructure/*.csproj TaxAppealPlatform.Infrastructure/

# Restore dependencies
RUN dotnet restore

# Copy all source files
COPY . .

# Build the application
WORKDIR /src/TaxAppealPlatform.Presentation
RUN dotnet build -c Release -o /app/build

# Publish the application
RUN dotnet publish -c Release -o /app/publish

# Use the official .NET 8 runtime image for running
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Copy published application
COPY --from=build /app/publish .

# Expose port 80
EXPOSE 80
EXPOSE 443

# Set environment variable
ENV ASPNETCORE_URLS=http://+:80

# Run the application
ENTRYPOINT ["dotnet", "TaxAppealPlatform.Presentation.dll"]

