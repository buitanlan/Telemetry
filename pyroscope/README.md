# Grafana Pyroscope - Continuous Profiling

## Overview

Pyroscope is an open-source continuous profiling platform that helps you analyze application performance at the code level. It collects and stores profiling data from your .NET application, allowing you to identify performance bottlenecks, memory leaks, and CPU hotspots.

## Architecture

```
TodoApi (.NET 9)
    │
    └─ Profiling Data ──▶ Pyroscope ──▶ Grafana
       (CPU, Memory,
        Allocations,
        Contention,
        Exceptions)
```

## What Pyroscope Profiles

1. **CPU Profiling**: Which methods consume the most CPU time
2. **Allocation Profiling**: Memory allocation patterns
3. **Contention Profiling**: Lock contention and thread synchronization issues
4. **Exception Profiling**: Exception throwing patterns

## Accessing Pyroscope

### Pyroscope UI
- **URL**: http://localhost:4040
- View flamegraphs and performance profiles directly

### Grafana Integration
- **URL**: http://localhost:3000
- Navigate to Explore → Select "Pyroscope" data source
- View profiling data alongside metrics and traces

## Understanding Flame Graphs

Flame graphs visualize profiling data:
- **Width**: Represents the proportion of time spent in a function
- **Height**: Shows the call stack depth
- **Color**: Different colors for different functions (no special meaning)

### Reading a Flame Graph
1. **Bottom**: Entry point of your application
2. **Top**: The actual functions doing the work
3. **Wide bars**: Functions consuming significant resources
4. **Look for plateaus**: Functions that spend time doing work (not just calling others)

## Profiling Types in TodoApi

### 1. CPU Profiling
Shows which code paths consume the most CPU time.

**Use cases**:
- Identify slow algorithms
- Find inefficient loops
- Optimize hot paths

### 2. Allocation Profiling
Tracks memory allocations.

**Use cases**:
- Find excessive object allocations
- Identify memory leaks
- Optimize garbage collection

### 3. Contention Profiling
Shows lock contention and thread synchronization issues.

**Use cases**:
- Identify threading bottlenecks
- Find deadlock risks
- Optimize concurrent code

### 4. Exception Profiling
Tracks exception throwing patterns.

**Use cases**:
- Find frequently thrown exceptions
- Identify error-prone code paths
- Optimize exception handling

## Configuration

The TodoApi uses the Pyroscope .NET profiler which is automatically attached at runtime via environment variables in the Docker container.

### Environment Variables
```yaml
# Pyroscope Configuration
PYROSCOPE_APPLICATION_NAME: "todoapi"
PYROSCOPE_SERVER_ADDRESS: "http://pyroscope:4040"
PYROSCOPE_PROFILING_ENABLED: "1"
PYROSCOPE_PROFILING_ALLOCATION_ENABLED: "true"
PYROSCOPE_PROFILING_CONTENTION_ENABLED: "true"
PYROSCOPE_PROFILING_EXCEPTION_ENABLED: "true"
PYROSCOPE_LABELS: "environment=development,version=1.0.0"

# .NET Profiler Attachment (automatically configured in Dockerfile)
CORECLR_ENABLE_PROFILING: "1"
CORECLR_PROFILER: "{BD1A650D-AC5D-4896-B64F-D6FA25D6B26A}"
CORECLR_PROFILER_PATH: "/app/Pyroscope.Profiler.Native.so"
LD_PRELOAD: "/app/Pyroscope.Linux.ApiWrapper.x64.so"
```

### How It Works
1. The Dockerfile downloads the Pyroscope .NET profiler during build
2. The profiler is attached to the .NET runtime via CLR Profiling API
3. No code changes required - profiling happens automatically
4. Profiling data is sent to Pyroscope server at http://pyroscope:4040

## Querying Profiles

### In Pyroscope UI (http://localhost:4040)

1. **Select Application**: Choose "todoapi"
2. **Select Profile Type**: CPU, allocations, contention, or exceptions
3. **Choose Time Range**: Default is last 1 hour
4. **Apply Filters**: Filter by tags (environment, version, host)

### In Grafana (http://localhost:3000)

1. Navigate to **Explore**
2. Select **Pyroscope** data source
3. Choose:
   - **Application**: todoapi
   - **Profile Type**: cpu, alloc_objects, alloc_space, contention, exceptions
   - **Time Range**: Adjust as needed
4. Add tag filters if needed

## Common Queries

### CPU Usage by Endpoint
Filter by endpoint or operation to see which API endpoints consume most CPU:
```
todoapi{endpoint="/api/todos"}
```

### Memory Allocations
View memory allocation patterns:
```
todoapi{profile_type="alloc_space"}
```

### Lock Contention
Identify synchronization issues:
```
todoapi{profile_type="contention"}
```

## Integration with Traces

Pyroscope can be correlated with distributed traces from Tempo:
1. View a slow trace in Grafana
2. Note the timestamp
3. Query Pyroscope for the same time range
4. Compare the flame graph with the trace spans

## Performance Impact

Pyroscope's profiler has minimal overhead:
- **CPU Profiling**: ~1-2% overhead
- **Allocation Profiling**: ~2-5% overhead
- **Contention Profiling**: ~1-2% overhead
- **Exception Profiling**: Negligible overhead

## Best Practices

### 1. Use in All Environments
- Enable profiling in development, staging, and production
- Different profiles for different environments help identify environment-specific issues

### 2. Continuous Monitoring
- Set up alerts for unusual patterns
- Regularly review profiles after deployments

### 3. Baseline Profiles
- Create baseline profiles of normal operation
- Compare against baselines when investigating issues

### 4. Profile Comparison
- Compare profiles before and after optimizations
- Use diff view to see improvements

### 5. Tag Strategy
- Use consistent tags across environments
- Add custom tags for important dimensions (version, region, etc.)

## Troubleshooting

### No Data in Pyroscope

1. **Check if Pyroscope is running**:
   ```bash
   docker logs todo-pyroscope
   ```

2. **Verify TodoApi is sending data**:
   ```bash
   docker logs todo-api | grep -i pyroscope
   ```

3. **Check network connectivity**:
   ```bash
   docker exec todo-api curl http://pyroscope:4040/health
   ```

### Profiler Not Starting

1. **Check configuration**:
   - Verify `Pyroscope__ServerAddress` is set correctly
   - Ensure application name is valid

2. **Check package installation**:
   ```bash
   dotnet list package | grep Pyroscope
   ```

### High Overhead

If profiling causes performance issues:
1. Disable allocation profiling (most expensive)
2. Reduce sampling rate
3. Profile only specific endpoints

## Advanced Features

### Custom Labels
Add custom labels to profile data:
```csharp
Profiler.Instance.AddLabel("user_type", "premium");
```

### On-Demand Profiling
Start/stop profiling programmatically:
```csharp
Profiler.Instance.Stop();
// ... code to not profile ...
Profiler.Instance.Resume();
```

### Profile Snapshots
Take snapshot of current profile:
```csharp
// Pyroscope automatically handles this via continuous profiling
```

## Production Considerations

### 1. Data Retention
- Configure retention policies based on storage capacity
- Keep recent data at full resolution
- Aggregate older data

### 2. Security
- Secure Pyroscope endpoint (not exposed publicly)
- Use authentication in production
- Encrypt data in transit

### 3. Scalability
- For high-traffic applications, consider:
  - Distributed Pyroscope setup
  - Object storage backend (S3, GCS, Azure Blob)
  - Load balancing

### 4. Cost Optimization
- Reduce sampling rate for non-critical apps
- Use selective profiling for specific endpoints
- Implement storage tiering

## Grafana Dashboards

Create custom dashboards combining:
- **Metrics** (from InfluxDB): Request rate, error rate, latency
- **Traces** (from Tempo): Distributed traces, span details
- **Profiles** (from Pyroscope): CPU, memory, contention

This provides a complete observability picture:
1. Metrics show WHAT is happening
2. Traces show WHERE in the system
3. Profiles show WHY at the code level

## References

- [Pyroscope Documentation](https://grafana.com/docs/pyroscope/latest/)
- [.NET SDK Documentation](https://grafana.com/docs/pyroscope/latest/configure-client/language-sdks/dotnet/)
- [Flame Graph Interpretation](https://www.brendangregg.com/flamegraphs.html)
- [Continuous Profiling Best Practices](https://grafana.com/blog/2023/04/19/grafana-pyroscope-best-practices/)
