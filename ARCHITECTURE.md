# Architecture Documentation

## Overview

TodoApi is a cloud-native .NET 9 application designed with observability as a first-class concern. It demonstrates production-ready patterns for telemetry, monitoring, and distributed tracing.

## System Architecture

### High-Level Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                        Client Layer                          │
│  (Web Browser, cURL, Postman, Mobile Apps, etc.)           │
└────────────────────────┬────────────────────────────────────┘
                         │
                         ▼
┌─────────────────────────────────────────────────────────────┐
│                    Todo API (.NET 9)                        │
│  ┌───────────────────────────────────────────────────────┐ │
│  │  Minimal API Endpoints (Program.cs)                   │ │
│  │  - GET /api/todos                                      │ │
│  │  - POST /api/todos                                     │ │
│  │  - PUT /api/todos/{id}                                 │ │
│  │  - DELETE /api/todos/{id}                              │ │
│  └───────────────────────────────────────────────────────┘ │
│  ┌───────────────────────────────────────────────────────┐ │
│  │  OpenTelemetry SDK                                     │ │
│  │  - ActivitySource (Traces)                             │ │
│  │  - Meter (Metrics)                                     │ │
│  │  - OTLP Exporters                                      │ │
│  └───────────────────────────────────────────────────────┘ │
│  ┌───────────────────────────────────────────────────────┐ │
│  │  Data Access Layer (TodoRepository)                    │ │
│  │  - ADO.NET with Npgsql                                 │ │
│  │  - Parameterized queries                               │ │
│  │  - Instrumented operations                             │ │
│  └───────────────────────────────────────────────────────┘ │
└─────────────┬─────────────────────┬────────────────────────┘
              │                     │
              ▼                     ▼
    ┌─────────────────┐   ┌──────────────────┐
    │   PostgreSQL    │   │  Observability   │
    │   Database      │   │     Stack        │
    │                 │   │                  │
    │  - todos table  │   │  See below ──┐   │
    │  - indexes      │   │              │   │
    │  - constraints  │   │              │   │
    └─────────────────┘   └──────────────┼───┘
                                         │
        ┌────────────────────────────────┘
        │
        ▼
┌────────────────────────────────────────────────────────────┐
│              Observability Architecture                     │
│                                                             │
│  ┌──────────────┐        ┌──────────────┐                 │
│  │   Telegraf   │        │    Tempo     │                 │
│  │              │        │              │                 │
│  │ OTLP Receiver│        │ OTLP Receiver│                 │
│  │ (Metrics)    │        │ (Traces)     │                 │
│  └──────┬───────┘        └──────┬───────┘                 │
│         │                       │                          │
│         ▼                       ▼                          │
│  ┌──────────────┐        ┌──────────────┐                 │
│  │   InfluxDB   │        │    Tempo     │                 │
│  │              │        │   Storage    │                 │
│  │ Time-series  │        │              │                 │
│  │   Storage    │        │   (Local)    │                 │
│  └──────┬───────┘        └──────┬───────┘                 │
│         │                       │                          │
│         └───────────┬───────────┘                          │
│                     ▼                                      │
│              ┌──────────────┐                              │
│              │   Grafana    │                              │
│              │              │                              │
│              │  Dashboards  │                              │
│              │   & Explore  │                              │
│              └──────────────┘                              │
└────────────────────────────────────────────────────────────┘
```

## Component Details

### 1. Todo API (.NET 9)

**Technology**: ASP.NET Core 9 with Minimal APIs

**Responsibilities**:
- HTTP endpoint handling
- Business logic execution
- Data access coordination
- Telemetry generation

**Key Features**:
- Minimal APIs for reduced boilerplate
- Built-in OpenTelemetry instrumentation
- Dependency injection
- Environment-based configuration

**Code Organization**:
```
TodoApi/
├── Program.cs              # Entry point, middleware, endpoints
├── Models/
│   └── TodoItem.cs        # Domain models and DTOs
└── Data/
    └── TodoRepository.cs  # Data access with ADO.NET
```

### 2. Data Layer

**Technology**: ADO.NET with Npgsql

**Why ADO.NET?**
- Lightweight and performant
- Full control over SQL
- Minimal overhead
- Easy to instrument

**Database Schema**:
```sql
CREATE TABLE todos (
    id SERIAL PRIMARY KEY,
    title VARCHAR(255) NOT NULL,
    description TEXT,
    is_completed BOOLEAN DEFAULT FALSE,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    completed_at TIMESTAMP
);
```

**Indexes**:
- `idx_todos_is_completed` - Fast filtering by completion status
- `idx_todos_created_at` - Efficient sorting by creation date

### 3. OpenTelemetry Integration

**Metrics Collection**:
- **Automatic**: HTTP requests, runtime metrics, system metrics
- **Custom**: Business metrics (todos created, completed, deleted)

**Tracing**:
- **Automatic**: HTTP requests, database calls
- **Custom**: Business operations with custom spans

**Exporters**:
- OTLP/gRPC to Telegraf (metrics)
- OTLP/gRPC to Tempo (traces)
- Console (debugging)

**Configuration**:
```csharp
builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource => resource
        .AddService(serviceName, serviceVersion)
        .AddAttributes(...))
    .WithMetrics(metrics => metrics
        .AddAspNetCoreInstrumentation()
        .AddRuntimeInstrumentation()
        .AddMeter(serviceName)
        .AddOtlpExporter())
    .WithTracing(tracing => tracing
        .AddAspNetCoreInstrumentation()
        .AddSource(serviceName)
        .AddOtlpExporter());
```

### 4. Telegraf

**Purpose**: Metrics collection and aggregation

**Configuration**:
- OTLP input plugin on port 4317/4318
- System metrics inputs (CPU, memory, disk, network)
- InfluxDB v2 output plugin

**Flow**:
1. Receive OTLP metrics from Todo API
2. Collect system metrics
3. Aggregate and batch
4. Export to InfluxDB

### 5. InfluxDB

**Purpose**: Time-series metrics storage

**Schema**:
- Organization: `todoorg`
- Bucket: `metrics`
- Retention: Default (infinite)

**Stored Metrics**:
- Application metrics (HTTP, custom business metrics)
- System metrics (CPU, memory, disk, network)
- Runtime metrics (.NET GC, thread pool)

### 6. Grafana Tempo

**Purpose**: Distributed tracing backend

**Storage**: Local filesystem (configurable for production)

**Features**:
- OTLP receiver
- Trace search by service, operation, duration
- Trace visualization with span details
- Metrics generation from traces

**Configuration**:
```yaml
distributor:
  receivers:
    otlp:
      protocols:
        http: 0.0.0.0:4318
        grpc: 0.0.0.0:4317
```

### 7. Grafana

**Purpose**: Unified visualization and exploration

**Data Sources**:
- InfluxDB (metrics) - pre-provisioned
- Tempo (traces) - pre-provisioned

**Dashboards**:
- Todo API Overview - pre-configured
- Explore view for ad-hoc queries

## Data Flow

### Request Flow

1. **Client** sends HTTP request
2. **ASP.NET Core** middleware pipeline:
   - CORS
   - OpenTelemetry instrumentation (creates trace)
   - Routing
3. **Minimal API endpoint** handler:
   - Validation
   - Creates custom span
   - Increments metrics
4. **TodoRepository** (ADO.NET):
   - Creates database span
   - Executes SQL
   - Maps results
5. **Response** returned to client
6. **Telemetry** exported:
   - Metrics → Telegraf → InfluxDB
   - Traces → Tempo

### Telemetry Flow

```
┌─────────────┐
│  Todo API   │
└──────┬──────┘
       │
       ├─────────────────────────┐
       │                         │
       ▼                         ▼
┌──────────────┐          ┌──────────────┐
│  Telegraf    │          │    Tempo     │
│  (Metrics)   │          │   (Traces)   │
└──────┬───────┘          └──────┬───────┘
       │                         │
       ▼                         │
┌──────────────┐                 │
│   InfluxDB   │                 │
└──────┬───────┘                 │
       │                         │
       └───────────┬─────────────┘
                   │
                   ▼
            ┌──────────────┐
            │   Grafana    │
            │ (Dashboard)  │
            └──────────────┘
```

## Scalability Considerations

### Current Setup (Development)
- Single instance of each service
- Local storage for Tempo
- No replication

### Production Recommendations

1. **Todo API**:
   - Horizontal scaling with load balancer
   - Multiple instances behind reverse proxy
   - Health checks for auto-recovery

2. **PostgreSQL**:
   - Primary-replica setup
   - Connection pooling
   - Read replicas for reporting

3. **InfluxDB**:
   - Clustered deployment
   - Retention policies
   - Downsampling for long-term storage

4. **Tempo**:
   - Object storage backend (S3, GCS, Azure Blob)
   - Distributed compactors
   - Query frontend scaling

5. **Grafana**:
   - High availability setup
   - External database for dashboards
   - Caching layer

## Security Considerations

### Current Setup (Development)
- Default passwords
- No TLS/SSL
- Open CORS policy
- No authentication

### Production Recommendations

1. **API**:
   - HTTPS only
   - API authentication (JWT, OAuth2)
   - Rate limiting
   - CORS restrictions

2. **Database**:
   - Strong passwords
   - TLS connections
   - Network isolation
   - Least privilege access

3. **Observability Stack**:
   - Authentication enabled
   - HTTPS for Grafana
   - Secret management
   - Network segmentation

## Monitoring and Alerting

### Key Metrics to Monitor

1. **Application Health**:
   - HTTP request rate
   - Error rate (4xx, 5xx)
   - Request duration (p50, p95, p99)

2. **Business Metrics**:
   - Todos created/deleted per minute
   - Active todo count
   - Completion rate

3. **System Health**:
   - CPU usage
   - Memory usage
   - Database connections
   - Disk I/O

### Alert Rules (Recommended)

- Error rate > 5% for 5 minutes
- p95 latency > 500ms for 5 minutes
- CPU > 80% for 10 minutes
- Memory > 90% for 5 minutes
- Database connection pool exhaustion

## Performance Characteristics

### Expected Performance

- **Throughput**: 1000+ requests/second (single instance)
- **Latency**: 
  - p50: < 10ms
  - p95: < 50ms
  - p99: < 100ms
- **Database**: < 5ms query time

### Optimization Opportunities

1. **Caching**: Add Redis for frequently accessed todos
2. **Connection Pooling**: Configure Npgsql connection pooling
3. **Batch Operations**: Implement bulk create/update
4. **Async Processing**: Queue for heavy operations
5. **Database Indexes**: Add based on query patterns

## Testing Strategy

### Unit Tests
- Repository methods
- Business logic
- Validation

### Integration Tests
- API endpoints
- Database operations
- OpenTelemetry instrumentation

### Load Tests
- Stress testing with k6, JMeter, or Artillery
- Verify metrics accuracy under load
- Trace sampling validation

### Observability Tests
- Verify metrics are collected
- Ensure traces are complete
- Validate dashboard queries

## Deployment

### Docker Compose (Current)
```bash
docker-compose up -d
```

### Kubernetes (Future)
- Helm charts for each component
- ConfigMaps for configuration
- Secrets for sensitive data
- HPA for auto-scaling
- Ingress for routing

### Cloud Deployment
- Azure: App Service, Azure Database for PostgreSQL
- AWS: ECS/EKS, RDS PostgreSQL
- GCP: Cloud Run, Cloud SQL

## Development Workflow

1. **Local Development**:
   - Run services with Docker Compose
   - Hot reload with `dotnet watch`
   - Real-time telemetry in Grafana

2. **Code Changes**:
   - Update code
   - Rebuild container: `docker-compose up -d --build todoapi`
   - Verify in Swagger and Grafana

3. **Testing**:
   - Generate traffic with scripts
   - Observe metrics in Grafana
   - Verify traces in Tempo

## Conclusion

This architecture demonstrates a modern, observable .NET application with:
- Clean separation of concerns
- Comprehensive telemetry
- Production-ready patterns
- Scalability considerations

The design emphasizes:
- **Simplicity**: Minimal dependencies, clear structure
- **Observability**: Metrics, traces, and logs as first-class citizens
- **Performance**: Lightweight data access, efficient instrumentation
- **Maintainability**: Standard patterns, comprehensive documentation

