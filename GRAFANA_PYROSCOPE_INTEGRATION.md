# Grafana Pyroscope Integration - Setup Complete ✅

## Status

✅ **Pyroscope Plugin Installed**: grafana-pyroscope-app @ 1.10.0  
✅ **Data Source Configured**: Pyroscope (UID: P02E4190217B50628)  
✅ **Health Check**: Data source is working  
✅ **Server Address**: http://pyroscope:4040  

## Access Pyroscope in Grafana

### Method 1: Via Explore
1. Open Grafana: http://localhost:3000
2. Login: `admin` / `admin`
3. Click **Explore** (compass icon in left sidebar)
4. Select **Pyroscope** from the data source dropdown
5. Choose your profile type and application

### Method 2: Via Pyroscope App
1. Open Grafana: http://localhost:3000
2. Navigate to **Apps** → **Grafana Pyroscope**
3. Click **Explore Profiles**

### Method 3: Direct Pyroscope UI
- Open: http://localhost:4040
- Select application: `todoapi`
- Choose profile type: cpu, allocations, contention, exceptions

## Available Profile Types

| Profile Type | What It Shows | Use Case |
|-------------|---------------|----------|
| **cpu** | CPU usage by function | Find slow code paths |
| **alloc_objects** | Object allocation count | Reduce allocations |
| **alloc_space** | Memory allocated (bytes) | Find memory leaks |
| **contention** | Lock contention | Optimize threading |
| **exceptions** | Exception patterns | Find error-prone code |

## Quick Test

Generate some traffic to see profiles:

```powershell
# Generate API traffic
for ($i = 1; $i -le 50; $i++) {
    curl http://localhost:8080/api/todos
    curl http://localhost:8080/health
    Start-Sleep -Milliseconds 100
}
```

Then view profiles in:
- **Grafana**: http://localhost:3000 → Explore → Pyroscope
- **Pyroscope UI**: http://localhost:4040

## Grafana Data Source Configuration

The Pyroscope data source is automatically provisioned from:
- File: `grafana/provisioning/datasources/pyroscope.yaml`
- Type: `grafana-pyroscope-datasource`
- URL: `http://pyroscope:4040`

## Labels Applied

Profiling data is tagged with:
- `environment`: development
- `version`: 1.0.0

You can filter by these labels in Grafana/Pyroscope UI.

## Integration with Other Data Sources

Combine Pyroscope with other data sources:

```
┌─────────────┐
│  InfluxDB   │ ← Metrics (what's happening)
├─────────────┤
│    Tempo    │ ← Traces (where in the system)
├─────────────┤
│  Pyroscope  │ ← Profiles (why at code level)
└─────────────┘
```

## Troubleshooting

### No Applications Showing
If no applications appear in Pyroscope:
1. Check if profiler is loaded: `docker logs todo-api`
2. Verify environment variables: `docker exec todo-api env | grep PYROSCOPE`
3. Check Pyroscope logs: `docker logs todo-pyroscope`

### Data Source Health Check Fails
```powershell
# Test connectivity from Grafana to Pyroscope
docker exec todo-grafana wget -O- http://pyroscope:4040
```

### Plugin Not Showing
```powershell
# Verify plugin installation
docker exec todo-grafana grafana cli plugins ls | Select-String pyroscope

# Restart Grafana
docker-compose restart grafana
```

## Next Steps

1. ✅ Explore CPU profiles in Grafana
2. ✅ Create custom dashboards combining metrics + traces + profiles
3. ✅ Set up alerts on performance anomalies
4. ✅ Document baseline performance profiles

## References

- [Grafana Pyroscope Plugin](https://grafana.com/docs/grafana/latest/datasources/grafana-pyroscope/)
- [Pyroscope Documentation](https://grafana.com/docs/pyroscope/latest/)
- [Flame Graphs Guide](https://www.brendangregg.com/flamegraphs.html)
