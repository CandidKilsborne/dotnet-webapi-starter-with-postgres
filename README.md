# .NET 10 Web API Starter with Aspire 13 and PostgreSQL

A modern, production-ready .NET 10 Web API template using .NET Aspire 13 for cloud-native orchestration and PostgreSQL as the database. Optimized for ARM64 architectures (including Qualcomm-based Surface devices).

## Features

- **.NET 10** - Latest .NET framework with improved performance and features
- **.NET Aspire 13** - Cloud-native orchestration and service discovery
- **PostgreSQL** - Reliable, open-source relational database
- **Entity Framework Core 10** - Modern ORM with migrations support
- **OpenTelemetry** - Built-in observability (metrics, traces, and logs)
- **Swagger/OpenAPI** - Interactive API documentation
- **Health Checks** - Production-ready health monitoring endpoints
- **ARM64 Compatible** - Works seamlessly on Qualcomm ARM-based devices

## Project Structure

```
StarterApi/
├── src/
│   ├── StarterApi.AppHost/          # Aspire orchestration host
│   ├── StarterApi.ServiceDefaults/   # Shared service configuration
│   └── StarterApi.Api/               # Web API project
├── StarterApi.sln                    # Solution file
└── global.json                       # .NET SDK version specification
```

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) or later
- [Docker Desktop](https://www.docker.com/products/docker-desktop) (for PostgreSQL container)
- [.NET Aspire workload](https://learn.microsoft.com/dotnet/aspire/fundamentals/setup-tooling)

### Install .NET Aspire Workload

```bash
dotnet workload update
dotnet workload install aspire
```

## Getting Started

### 1. Clone the Repository

```bash
git clone <your-repo-url>
cd dotnet-webapi-starter-with-postgres
```

### 2. Run the Application

The easiest way to run the application is through the Aspire AppHost, which will automatically start PostgreSQL and the API:

```bash
cd src/StarterApi.AppHost
dotnet run
```

This will:
- Start a PostgreSQL container
- Start the Web API
- Open the Aspire Dashboard in your browser (https://localhost:17260)

### 3. Access the API

Once running, you can access:

- **API**: https://localhost:7186
- **Swagger UI**: https://localhost:7186/swagger
- **Aspire Dashboard**: https://localhost:17260
- **Health Check**: https://localhost:7186/health

## API Endpoints

The starter includes a sample CRUD API for managing items:

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/items` | Get all items |
| GET | `/api/items/{id}` | Get item by ID |
| POST | `/api/items` | Create new item |
| PUT | `/api/items/{id}` | Update item |
| DELETE | `/api/items/{id}` | Delete item |
| GET | `/api/weatherforecast` | Sample weather forecast |

### Sample Request

```bash
# Get all items
curl https://localhost:7186/api/items

# Create a new item
curl -X POST https://localhost:7186/api/items \
  -H "Content-Type: application/json" \
  -d '{
    "name": "New Item",
    "description": "A new sample item",
    "isActive": true
  }'
```

## Database Migrations

The application automatically applies migrations on startup in development mode. To manage migrations manually:

### Create a New Migration

```bash
cd src/StarterApi.Api
dotnet ef migrations add YourMigrationName
```

### Apply Migrations

```bash
dotnet ef database update
```

### Remove Last Migration

```bash
dotnet ef migrations remove
```

## Configuration

### Connection Strings

Connection strings are automatically managed by Aspire. The AppHost configures PostgreSQL and injects the connection string into the API project.

To customize PostgreSQL settings, edit `src/StarterApi.AppHost/Program.cs`:

```csharp
var postgres = builder.AddPostgres("postgres")
    .WithDataVolume()
    .WithPgAdmin();
```

### Application Settings

Configure application behavior in `src/StarterApi.Api/appsettings.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

## Development

### Running Individual Projects

Run the API directly (requires PostgreSQL to be running):

```bash
cd src/StarterApi.Api
dotnet run
```

### Using pgAdmin

The AppHost includes pgAdmin for database management:

1. Run the AppHost
2. Open the Aspire Dashboard
3. Find the pgAdmin resource and click its endpoint
4. Login with default credentials (configured in AppHost)

### Hot Reload

The project supports hot reload for faster development:

```bash
dotnet watch run
```

## Production Deployment

### Building for Production

```bash
dotnet publish -c Release -o ./publish
```

### Docker Support

Create a `Dockerfile` in the API project for containerization:

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["src/StarterApi.Api/StarterApi.Api.csproj", "StarterApi.Api/"]
RUN dotnet restore "StarterApi.Api/StarterApi.Api.csproj"
COPY src/StarterApi.Api/ StarterApi.Api/
WORKDIR "/src/StarterApi.Api"
RUN dotnet build "StarterApi.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "StarterApi.Api.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "StarterApi.Api.dll"]
```

## ARM64 Compatibility

This project is fully compatible with ARM64 architectures, including:
- Apple Silicon (M1/M2/M3)
- Qualcomm Snapdragon (Surface Pro X, etc.)
- AWS Graviton

All dependencies (PostgreSQL, .NET runtime) have ARM64 support.

## Troubleshooting

### Docker not running

Ensure Docker Desktop is running before starting the AppHost:

```bash
docker ps
```

### Port already in use

If you get port conflicts, you can change the ports in:
- `src/StarterApi.AppHost/Properties/launchSettings.json`
- `src/StarterApi.Api/Properties/launchSettings.json`

### Missing Aspire workload

Install the Aspire workload:

```bash
dotnet workload install aspire
```

## Learn More

- [.NET Aspire Documentation](https://learn.microsoft.com/dotnet/aspire/)
- [Entity Framework Core](https://learn.microsoft.com/ef/core/)
- [PostgreSQL Documentation](https://www.postgresql.org/docs/)
- [ASP.NET Core Web API](https://learn.microsoft.com/aspnet/core/web-api/)

## License

This project is licensed under the MIT License.

## Contributing

Contributions are welcome! Please feel free to submit a Pull Request.
