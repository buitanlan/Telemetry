# Pyroscope Integration Summary

## What Was Added

### 1. Docker Services
- **Pyroscope**: Continuous profiling backend (http://localhost:4040)
- **Volume**: `pyroscope-data` for persistent storage

### 2. Grafana Integration
- **Data Source**: Pyroscope configured in Grafana
- **Access**: Via Grafana Explore at http://localhost:3000

### 3. TodoApi Profiling
- **Profiler**: Pyroscope .NET profiler v0.8.14
- **Attachment**: Automatic via CLR Profiling API
- **No Code Changes**: Works via environment variables

### 4. Profile Types Enabled
✅ CPU Profiling  
✅ Allocation Profiling  
✅ Contention Profiling  
✅ Exception Profiling  

## Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                     TodoApi (.NET 9)                         │
│                                                              │
│  ┌────────────────────────────────────────────────────────┐ │
│  │  Pyroscope .NET Profiler (CLR Profiling API)           │ │
│  │  - CPU sampling                                         │ │
│  │  - Memory allocations                                   │ │
│  │  - Lock contention                                      │ │
│  │  - Exception tracking                                   │ │
│  └──────────────────────┬─────────────────────────────────┘ │
└─────────────────────────┼───────────────────────────────────┘
                          │
                          ▼
                  ┌───────────────┐
                  │   Pyroscope   │
                  │    Server     │
                  │  (Port 4040)  │
                  └───────┬───────┘
                          │
                          ▼
                  ┌───────────────┐
                  │    Grafana    │
                  │  (Port 3000)  │
                  └───────────────┘
```

## Getting Started

### 1. Build and Start Services
```powershell
docker-compose up -d --build
```

The build will:
- Download the Pyroscope .NET profiler
- Install it in the container
- Configure environment variables

### 2. Verify Pyroscope is Running
```powershell
# Check Pyroscope logs
docker logs todo-pyroscope

# Check if TodoApi profiler is sending data
docker logs todo-api | Select-String -Pattern "pyroscope"

# Verify apps in Pyroscope
curl http://localhost:4040/api/apps
```

### 3. Access Pyroscope UI
- **URL**: http://localhost:4040
- **Application**: Select "todoapi"
- **Profile Type**: Choose cpu, alloc_objects, alloc_space, contention, or exceptions
- **Time Range**: Adjust as needed

### 4. Access via Grafana
- **URL**: http://localhost:3000
- **Login**: admin / admin
- **Navigate**: Explore → Pyroscope data source
- **Query**: Select todoapi and profile type

### 5. Generate Traffic
```powershell
# Run the traffic generation script
.\scripts\generate-traffic.ps1
```

## Environment Variables (docker-compose.yml)

```yaml
# Application identification
PYROSCOPE_APPLICATION_NAME: "todoapi"
PYROSCOPE_SERVER_ADDRESS: "http://pyroscope:4040"

# Enable profiling
PYROSCOPE_PROFILING_ENABLED: "1"
PYROSCOPE_PROFILING_ALLOCATION_ENABLED: "true"
PYROSCOPE_PROFILING_CONTENTION_ENABLED: "true"
PYROSCOPE_PROFILING_EXCEPTION_ENABLED: "true"

# Labels for filtering
PYROSCOPE_LABELS: "environment=development,version=1.0.0"

# CLR Profiler (automatically set in Dockerfile)
CORECLR_ENABLE_PROFILING: "1"
CORECLR_PROFILER: "{BD1A650D-AC5D-4896-B64F-D6FA25D6B26A}"
CORECLR_PROFILER_PATH: "/app/Pyroscope.Profiler.Native.so"
LD_PRELOAD: "/app/Pyroscope.Linux.ApiWrapper.x64.so"
```

## Profile Types Explained

### CPU Profile (`cpu`)
- **What**: Which methods consume CPU time
- **When**: Always-on, minimal overhead
- **Use**: Find hot paths, optimize algorithms

### Allocation Profile (`alloc_objects`, `alloc_space`)
- **What**: Memory allocation patterns
- **alloc_objects**: Number of objects allocated
- **alloc_space**: Bytes allocated
- **Use**: Find memory leaks, reduce GC pressure

### Contention Profile (`contention`)
- **What**: Lock contention and blocking
- **Use**: Optimize concurrent code, reduce deadlocks

### Exception Profile (`exceptions`)
- **What**: Exception throwing patterns
- **Use**: Find error-prone code paths

## Flame Graph Interpretation

```
┌────────────────────────────────────────┐ ← Deepest call
│          HttpContext.Response          │   (actual work)
├────────────────────────────────────────┤
│         TodoRepository.GetAll          │
├────────────────────────────────────────┤
│            GET /api/todos              │
├────────────────────────────────────────┤
│        ASP.NET Core Middleware         │
└────────────────────────────────────────┘ ← Entry point

Width = % of time/allocations
Color = Different functions (no meaning)
```

**Reading Tips**:
- **Wide bars**: High resource consumption
- **Plateaus**: Functions doing actual work
- **Towers**: Deep call stacks
- **Hover**: See exact percentages

## Integration with Other Telemetry

Pyroscope complements the existing observability stack:

| Tool | What | When | Why |
|------|------|------|-----|
| **InfluxDB** | Metrics | Aggregate trends | WHAT is happening |
| **Tempo** | Traces | Request flows | WHERE in the system |
| **Pyroscope** | Profiles | Code-level | WHY it's slow |

### Example Workflow
1. **Metrics** show high latency on `/api/todos` endpoint
2. **Traces** show the database query is slow
3. **Profiles** reveal inefficient LINQ query causing CPU spike

## Performance Impact

Profiling overhead is minimal:
- CPU: ~1-2%
- Allocations: ~2-5%
- Contention: ~1-2%
- Exceptions: <1%

Safe for production use!

## Useful Queries

### In Pyroscope UI
```
# All CPU usage
todoapi{}

# Filter by environment
todoapi{environment="development"}

# Specific time range
Use the time picker in UI
```

### In Grafana Explore
1. Select "Pyroscope" data source
2. Choose profile type from dropdown
3. Add label filters
4. Adjust time range

## Troubleshooting

### No data appearing in Pyroscope

**Check profiler loaded**:
```powershell
docker logs todo-api 2>&1 | Select-String -Pattern "profiler"
```

**Check connectivity**:
```powershell
docker exec todo-api curl -v http://pyroscope:4040
```

**Check Pyroscope apps**:
```powershell
curl http://localhost:4040/api/apps
```

### Build fails downloading profiler

If the Pyroscope profiler download fails:
1. Check internet connectivity
2. Verify the download URL is accessible
3. Check GitHub releases: https://github.com/grafana/pyroscope-dotnet/releases

### High memory usage

If Pyroscope uses too much memory:
1. Configure retention policies
2. Reduce profiling frequency
3. Disable allocation profiling

## Production Checklist

- [ ] Configure authentication for Pyroscope
- [ ] Set up data retention policies
- [ ] Configure HTTPS for Pyroscope endpoint
- [ ] Set up persistent storage (not Docker volume)
- [ ] Configure alerts on profile anomalies
- [ ] Document baseline profiles
- [ ] Train team on flame graph interpretation

## References

- [Pyroscope Documentation](https://grafana.com/docs/pyroscope/latest/)
- [.NET Profiler GitHub](https://github.com/grafana/pyroscope-dotnet)
- [Flame Graphs Explained](https://www.brendangregg.com/flamegraphs.html)

## Next Steps

1. **Generate traffic** and explore profiles
2. **Create Grafana dashboards** combining metrics, traces, and profiles
3. **Set up alerts** on performance anomalies
4. **Document baseline** performance profiles
5. **Optimize hot paths** identified in profiles
