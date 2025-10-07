# Quick Start Guide

Get the Todo API with Observability up and running in 5 minutes!

## Prerequisites

- Docker and Docker Compose installed
- 8GB+ RAM available
- Ports available: 3000, 3200, 4317, 4318, 5432, 8080, 8086

## Step 1: Start All Services (2 minutes)

```bash
# Navigate to project directory
cd Telemetry

# Start all services
docker-compose up -d

# Wait for services to be healthy (30-60 seconds)
docker-compose ps
```

Expected output:
```
NAME                IMAGE                      STATUS
todo-api            todoapi                    Up (healthy)
todo-postgres       postgres:16-alpine         Up (healthy)
todo-influxdb       influxdb:2.7-alpine        Up
todo-telegraf       telegraf:1.32-alpine       Up
todo-tempo          grafana/tempo:latest       Up
todo-grafana        grafana/grafana:latest     Up
```

## Step 2: Verify API (30 seconds)

```bash
# Test the API
curl http://localhost:8080/api/todos

# Or open in browser
# http://localhost:8080/swagger
```

Expected: JSON array with sample todos

## Step 3: Open Grafana (1 minute)

1. Open http://localhost:3000
2. Login:
   - Username: `admin`
   - Password: `admin`
3. Skip password change (or set new password)
4. Go to **Dashboards** → **Todo API - Overview Dashboard**

You should see pre-populated metrics from the sample data!

## Step 4: Generate Traffic (1 minute)

### Option A: PowerShell (Windows)
```powershell
.\scripts\generate-traffic.ps1 -NumRequests 50
```

### Option B: Bash (Linux/Mac)
```bash
chmod +x scripts/generate-traffic.sh
./scripts/generate-traffic.sh 50
```

### Option C: Manual cURL
```bash
# Create a todo
curl -X POST http://localhost:8080/api/todos \
  -H "Content-Type: application/json" \
  -d '{"title":"My First Todo","description":"Testing the API"}'

# Get all todos
curl http://localhost:8080/api/todos

# Update a todo (mark as completed)
curl -X PUT http://localhost:8080/api/todos/1 \
  -H "Content-Type: application/json" \
  -d '{"isCompleted":true}'
```

## Step 5: Explore Telemetry (30 seconds)

### View Metrics
1. In Grafana, the **Todo API - Overview Dashboard** will now show:
   - HTTP request rate (increasing!)
   - Request duration
   - Todos created/completed
   - System metrics (CPU, memory)

### View Traces
1. In Grafana, click **Explore** (compass icon)
2. Select **Tempo** data source
3. Click **Search**
4. Click on any trace to see:
   - Full request timeline
   - Database operations
   - Custom spans
   - Tags and metadata

### Query Metrics Directly
1. In Grafana **Explore**
2. Select **InfluxDB** data source
3. Try this query:
   ```flux
   from(bucket: "metrics")
     |> range(start: -15m)
     |> filter(fn: (r) => r["_measurement"] == "todo.created")
   ```

## Common Tasks

### View Logs
```bash
# All services
docker-compose logs -f

# Specific service
docker-compose logs -f todoapi
docker-compose logs -f postgres
docker-compose logs -f telegraf
```

### Restart a Service
```bash
docker-compose restart todoapi
```

### Stop Everything
```bash
docker-compose down
```

### Stop and Remove All Data
```bash
docker-compose down -v
```

## Access Points

| Service | URL | Credentials |
|---------|-----|-------------|
| **Todo API** | http://localhost:8080 | - |
| **Swagger UI** | http://localhost:8080/swagger | - |
| **Grafana** | http://localhost:3000 | admin / admin |
| **InfluxDB** | http://localhost:8086 | admin / adminpass123 |
| **Tempo** | http://localhost:3200 | - |

## What to Explore

### 1. API Functionality
- ✅ Create, read, update, delete todos
- ✅ Validation and error handling
- ✅ Swagger documentation

### 2. Metrics (Grafana Dashboard)
- ✅ HTTP request rate and duration
- ✅ Custom business metrics (todos created, completed, deleted)
- ✅ Active todo count
- ✅ System resources (CPU, memory)
- ✅ Requests by endpoint (pie chart)

### 3. Distributed Tracing (Grafana Tempo)
- ✅ End-to-end request traces
- ✅ Database operation timing
- ✅ Custom span attributes
- ✅ Error tracking

### 4. Advanced Queries
- ✅ Flux queries in InfluxDB
- ✅ Trace search by service/operation
- ✅ Custom dashboard creation

## Troubleshooting

### Problem: Services won't start
```bash
# Check logs
docker-compose logs

# Ensure ports are free
netstat -ano | findstr "8080"  # Windows
lsof -i :8080                   # Mac/Linux

# Rebuild containers
docker-compose up -d --build
```

### Problem: No metrics in Grafana
```bash
# Verify Telegraf is receiving data
docker-compose logs telegraf | grep -i "otlp"

# Check API logs
docker-compose logs todoapi | grep -i "exporter"

# Restart Telegraf
docker-compose restart telegraf
```

### Problem: Can't connect to database
```bash
# Check PostgreSQL is ready
docker-compose exec postgres pg_isready -U todouser

# Verify connection
docker-compose exec postgres psql -U todouser -d tododb -c "SELECT COUNT(*) FROM todos;"
```

### Problem: Grafana shows "No data"
1. Wait 30 seconds (data may be buffering)
2. Adjust time range (top right) to "Last 5 minutes"
3. Verify data source: **Configuration** → **Data sources** → **InfluxDB** → **Test**

## Next Steps

1. **Read the Documentation**
   - `README.md` - Complete guide
   - `ARCHITECTURE.md` - System design

2. **Customize**
   - Modify `TodoApi/Program.cs` to add features
   - Create new Grafana dashboards
   - Add custom metrics

3. **Experiment**
   - Add authentication
   - Implement caching
   - Add more endpoints
   - Create alerts in Grafana

4. **Learn**
   - Explore OpenTelemetry documentation
   - Study Flux query language
   - Learn Grafana dashboard creation

## Need Help?

- Check logs: `docker-compose logs -f`
- Verify services: `docker-compose ps`
- Review README.md for detailed documentation
- Check ARCHITECTURE.md for system design

---

**Congratulations! You now have a fully instrumented .NET 9 API with production-grade observability! 🎉**

