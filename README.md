# TodoApi - .NET 9 Todo Application with Advanced Observability

A comprehensive .NET 9 Todo application demonstrating best practices for observability, telemetry, and monitoring using OpenTelemetry, InfluxDB, Grafana Tempo, and Grafana.

## 🚀 Features

- **Modern .NET 9 Web API** with minimal APIs
- **ADO.NET** for lightweight database access
- **PostgreSQL** database with sample data
- **OpenTelemetry** auto-instrumentation for metrics and distributed tracing
- **InfluxDB v2** for time-series metrics storage
- **Telegraf** for metrics collection and aggregation
- **Grafana Tempo** for distributed tracing
- **Grafana** dashboards for unified visualization
- **Docker Compose** for easy orchestration
- **CRUD operations** for Todo items
- **Health checks** and API documentation

## 📋 Architecture

```
┌─────────────┐
│   Todo API  │ ────> OpenTelemetry SDK
│  (.NET 9)   │
└─────────────┘
       │
       ├──> PostgreSQL (Data)
       │
       ├──> Telegraf (Metrics via OTLP)
       │         │
       │         └──> InfluxDB (Storage)
       │                   │
       │                   └──> Grafana (Visualization)
       │
       └──> Tempo (Traces via OTLP)
                  │
                  └──> Grafana (Visualization)
```

## 🛠️ Technology Stack

| Component | Technology | Purpose |
|-----------|-----------|---------|
| API Framework | .NET 9 Minimal APIs | High-performance web API |
| Database | PostgreSQL 16 | Relational data storage |
| Data Access | ADO.NET | Lightweight database access |
| Metrics Backend | InfluxDB v2 | Time-series metrics storage |
| Metrics Collector | Telegraf | OTLP receiver and metrics aggregation |
| Tracing Backend | Grafana Tempo | Distributed tracing storage |
| Visualization | Grafana | Unified dashboards |
| Instrumentation | OpenTelemetry | Automatic telemetry collection |
| Orchestration | Docker Compose | Service management |

## 📦 Prerequisites

- [Docker](https://www.docker.com/get-started) (with Docker Compose)
- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) (for local development)
- Git

## 🚀 Quick Start

### 1. Clone the Repository

```bash
git clone <repository-url>
cd Telemetry
```

### 2. Start All Services

```bash
docker-compose up -d
```

This will start:
- PostgreSQL (port 5432)
- InfluxDB (port 8086)
- Telegraf (ports 4317, 4318)
- Grafana Tempo (port 3200)
- Grafana (port 3000)
- Todo API (port 8080)

### 3. Verify Services

```bash
# Check all services are running
docker-compose ps

# View logs
docker-compose logs -f todoapi
```

### 4. Access the Application

| Service | URL | Credentials |
|---------|-----|-------------|
| **Todo API** | http://localhost:8080 | - |
| **Swagger UI** | http://localhost:8080/swagger | - |
| **Grafana** | http://localhost:3000 | admin / admin |
| **InfluxDB** | http://localhost:8086 | admin / adminpass123 |

## 📊 Observability Features

### Metrics

The application exposes the following custom metrics:

- `todo.created` - Counter for todos created
- `todo.completed` - Counter for todos marked as completed
- `todo.deleted` - Counter for todos deleted
- `todo.active` - Gauge for active (incomplete) todos

Plus automatic metrics from OpenTelemetry:
- HTTP request duration and count
- .NET runtime metrics (GC, thread pool, etc.)
- System metrics (CPU, memory, disk, network)

### Distributed Tracing

Every HTTP request is automatically traced with:
- Request/response details
- Database operations
- Custom spans for business logic
- Error tracking with exceptions

### Grafana Dashboards

Pre-configured dashboards available at http://localhost:3000:

1. **Todo API - Overview Dashboard**
   - HTTP request rate and duration
   - Todo metrics (created, completed, active)
   - Requests by endpoint
   - System metrics (CPU, memory)

## 🔌 API Endpoints

### Health & Info

```bash
# Root endpoint
GET http://localhost:8080/

# Health check
GET http://localhost:8080/health
```

### Todo Operations

```bash
# Get all todos
GET http://localhost:8080/api/todos

# Get todo by ID
GET http://localhost:8080/api/todos/{id}

# Create new todo
POST http://localhost:8080/api/todos
Content-Type: application/json

{
  "title": "Learn OpenTelemetry",
  "description": "Study distributed tracing"
}

# Update todo
PUT http://localhost:8080/api/todos/{id}
Content-Type: application/json

{
  "title": "Updated title",
  "description": "Updated description",
  "isCompleted": true
}

# Delete todo
DELETE http://localhost:8080/api/todos/{id}
```

## 📝 Example Usage

### Using cURL

```bash
# Create a todo
curl -X POST http://localhost:8080/api/todos \
  -H "Content-Type: application/json" \
  -d '{"title":"Test Todo","description":"This is a test"}'

# Get all todos
curl http://localhost:8080/api/todos

# Update todo (mark as completed)
curl -X PUT http://localhost:8080/api/todos/1 \
  -H "Content-Type: application/json" \
  -d '{"isCompleted":true}'

# Delete todo
curl -X DELETE http://localhost:8080/api/todos/1
```

### Using PowerShell

```powershell
# Create a todo
$body = @{
    title = "Test Todo"
    description = "This is a test"
} | ConvertTo-Json

Invoke-RestMethod -Uri http://localhost:8080/api/todos `
  -Method Post -Body $body -ContentType "application/json"

# Get all todos
Invoke-RestMethod -Uri http://localhost:8080/api/todos

# Update todo
$updateBody = @{
    isCompleted = $true
} | ConvertTo-Json

Invoke-RestMethod -Uri http://localhost:8080/api/todos/1 `
  -Method Put -Body $updateBody -ContentType "application/json"
```

## 🔍 Viewing Telemetry Data

### Metrics in Grafana

1. Open Grafana at http://localhost:3000
2. Login with `admin` / `admin`
3. Navigate to **Dashboards** → **Todo API - Overview Dashboard**
4. Explore metrics panels showing:
   - HTTP request rate and latency
   - Todo operations (created, completed, active)
   - System resources (CPU, memory)

### Traces in Grafana

1. In Grafana, go to **Explore**
2. Select **Tempo** as the data source
3. Use **Search** to find traces by:
   - Service name: `TodoApi`
   - Operation name: e.g., `GET /api/todos`
   - Duration range
4. Click on a trace to see the detailed span timeline

### Metrics in InfluxDB

1. Open InfluxDB at http://localhost:8086
2. Login with `admin` / `adminpass123`
3. Go to **Data Explorer**
4. Select bucket: `metrics`
5. Query metrics using Flux language

## 🏗️ Development

### Local Development (without Docker)

1. **Start PostgreSQL**:
   ```bash
   docker-compose up -d postgres
   ```

2. **Start Observability Stack**:
   ```bash
   docker-compose up -d influxdb telegraf tempo grafana
   ```

3. **Run the API**:
   ```bash
   cd TodoApi
   dotnet restore
   dotnet run
   ```

4. **Access Swagger UI**:
   http://localhost:5000/swagger (or the port shown in console)

### Project Structure

```
Telemetry/
├── TodoApi/                    # .NET 9 Web API
│   ├── Data/
│   │   └── TodoRepository.cs   # ADO.NET data access
│   ├── Models/
│   │   └── TodoItem.cs         # Domain models
│   ├── Program.cs              # Minimal API endpoints & OpenTelemetry setup
│   ├── appsettings.json        # Configuration
│   ├── TodoApi.csproj          # Project file
│   └── Dockerfile              # API container
├── postgres/
│   └── init.sql                # Database schema & seed data
├── telegraf/
│   └── telegraf.conf           # Telegraf configuration
├── tempo/
│   └── tempo.yaml              # Tempo configuration
├── grafana/
│   ├── provisioning/
│   │   ├── datasources/        # Auto-provision data sources
│   │   └── dashboards/         # Dashboard providers
│   └── dashboards/
│       └── todo-api-overview.json  # Pre-built dashboard
├── docker-compose.yml          # Service orchestration
└── README.md                   # This file
```

## 🔧 Configuration

### Environment Variables

Configure the Todo API via environment variables in `docker-compose.yml`:

```yaml
environment:
  ASPNETCORE_ENVIRONMENT: Development
  ConnectionStrings__DefaultConnection: "Host=postgres;..."
  OpenTelemetry__OtlpEndpoint: "http://telegraf:4317"
  OpenTelemetry__TempoEndpoint: "http://tempo:4317"
```

### InfluxDB Settings

Default InfluxDB configuration (can be changed in `docker-compose.yml`):
- Organization: `todoorg`
- Bucket: `metrics`
- Token: `my-super-secret-auth-token`
- Retention: Default (infinite)

### Grafana Data Sources

Pre-configured data sources:
- **InfluxDB**: Automatic provisioning with Flux language support
- **Tempo**: Automatic provisioning for distributed tracing

## 📈 Monitoring Best Practices

### Custom Instrumentation

Add custom spans in your code:

```csharp
using var activity = activitySource.StartActivity("CustomOperation");
activity?.SetTag("custom.attribute", "value");
// Your code here
```

Add custom metrics:

```csharp
var counter = meter.CreateCounter<long>("custom.metric");
counter.Add(1, new KeyValuePair<string, object?>("tag", "value"));
```

### Trace Context Propagation

OpenTelemetry automatically propagates trace context across:
- HTTP requests (W3C Trace Context)
- Database operations
- Internal service calls

## 🧪 Testing the Observability Stack

### Generate Test Traffic

```bash
# Bash script to generate traffic
for i in {1..10}; do
  curl -X POST http://localhost:8080/api/todos \
    -H "Content-Type: application/json" \
    -d "{\"title\":\"Test Todo $i\"}"
  sleep 1
done
```

```powershell
# PowerShell script to generate traffic
1..10 | ForEach-Object {
    $body = @{ title = "Test Todo $_" } | ConvertTo-Json
    Invoke-RestMethod -Uri http://localhost:8080/api/todos `
      -Method Post -Body $body -ContentType "application/json"
    Start-Sleep -Seconds 1
}
```

After generating traffic:
1. Check metrics in Grafana dashboard
2. Explore traces in Grafana → Tempo
3. Query raw metrics in InfluxDB

## 🐛 Troubleshooting

### Services Not Starting

```bash
# Check Docker logs
docker-compose logs [service-name]

# Restart a specific service
docker-compose restart [service-name]

# Rebuild containers
docker-compose up -d --build
```

### Database Connection Issues

```bash
# Verify PostgreSQL is ready
docker-compose exec postgres pg_isready -U todouser

# Check database logs
docker-compose logs postgres
```

### No Metrics Appearing

1. Verify Telegraf is receiving data:
   ```bash
   docker-compose logs telegraf
   ```

2. Check InfluxDB bucket:
   - Go to http://localhost:8086
   - Data Explorer → Select `metrics` bucket

3. Verify Todo API is sending telemetry:
   ```bash
   docker-compose logs todoapi | grep -i "otlp"
   ```

### No Traces in Tempo

1. Verify Tempo is running:
   ```bash
   curl http://localhost:3200/ready
   ```

2. Check API logs for trace exports:
   ```bash
   docker-compose logs todoapi
   ```

## 🧹 Cleanup

```bash
# Stop all services
docker-compose down

# Remove volumes (deletes all data)
docker-compose down -v

# Remove images
docker-compose down --rmi all
```

## 📚 Additional Resources

- [OpenTelemetry .NET Documentation](https://opentelemetry.io/docs/languages/net/)
- [Grafana Documentation](https://grafana.com/docs/)
- [InfluxDB Documentation](https://docs.influxdata.com/influxdb/)
- [Telegraf Documentation](https://docs.influxdata.com/telegraf/)
- [Grafana Tempo Documentation](https://grafana.com/docs/tempo/)
- [.NET 9 Documentation](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-9)

## 📄 License

This project is provided as-is for educational and demonstration purposes.

## 🤝 Contributing

Contributions are welcome! Please feel free to submit issues or pull requests.

---

**Built with ❤️ using .NET 9, OpenTelemetry, and modern observability tools**

