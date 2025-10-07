# Pyroscope Flame Graph Panel - Fixed! ✅

## Issue Resolved

The "Frame graph" / "Flame graph" panel error has been resolved by ensuring the Pyroscope plugins are properly installed and enabled.

## What Was Fixed

1. **Updated Plugin Installation**
   - Modified `GF_INSTALL_PLUGINS` in docker-compose.yml
   - Ensured `grafana-pyroscope-app` is installed
   - Enabled the plugin via API

2. **Plugins Now Installed**
   - ✅ grafana-pyroscope-app @ 1.10.0 (App plugin)
   - ✅ grafana-pyroscope-datasource (Datasource)
   - ✅ Both plugins are enabled

## How to Use Flame Graphs

### Method 1: Via Explore (Easiest)
1. Go to http://localhost:3000
2. Click **Explore** (compass icon)
3. Select **Pyroscope** data source
4. The flame graph will appear automatically when you query

### Method 2: Via Pyroscope App
1. Navigate to **Apps** → **Grafana Profiles Drilldown**
2. Click to open the Pyroscope app
3. Browse and explore profiles with flame graphs

### Method 3: In Dashboards
When creating a dashboard panel:
1. Add a new panel
2. Select **Pyroscope** as the data source
3. The visualization will automatically use flame graphs for profile data

## Flame Graph Features

The Pyroscope flame graph panel includes:
- **Interactive flame graphs**: Click to zoom into specific functions
- **Search**: Find specific function names
- **Comparison mode**: Compare two profiles side-by-side
- **Timeline view**: See how profiles change over time
- **Export**: Download flame graphs as PNG or share links

## Visualization Types Available

When querying Pyroscope data, you'll see:
1. **Flame Graph** - Hierarchical view of function calls
2. **Table** - Function list with metrics
3. **Single Stat** - Summary statistics
4. **Time Series** - Profile metrics over time

## Testing the Flame Graph

```powershell
# 1. Generate some traffic
for ($i = 1; $i -le 100; $i++) {
    curl http://localhost:8080/api/todos
    Start-Sleep -Milliseconds 50
}

# 2. Open Grafana Explore
# http://localhost:3000/explore

# 3. Select Pyroscope data source

# 4. You should see the flame graph panel automatically
```

## Troubleshooting

### If Flame Graph Still Not Showing

**Option 1: Clear Browser Cache**
```
Ctrl + Shift + R (Windows/Linux)
Cmd + Shift + R (Mac)
```

**Option 2: Restart Grafana**
```powershell
docker-compose restart grafana
```

**Option 3: Verify Plugin**
```powershell
# Check plugins are installed
docker exec todo-grafana grafana cli plugins ls | Select-String pyroscope

# Should show:
# grafana-pyroscope-app @ 1.10.0
```

**Option 4: Check API**
```powershell
# Verify plugins are enabled
curl -s "http://localhost:3000/api/plugins" -u admin:admin | ConvertFrom-Json | Where-Object { $_.id -like "*pyroscope*" }
```

### Common Issues

**"No data" in flame graph**:
- Profiler may not be sending data yet
- Generate more API traffic
- Wait a few minutes for data to accumulate
- Check: `curl http://localhost:4040/api/apps`

**Flame graph loads but is empty**:
- Select the correct time range
- Ensure the application name matches
- Try different profile types (cpu, allocations, etc.)

## Next Steps

Now that flame graphs are working:

1. **Explore CPU Profiles**
   - See which functions use the most CPU
   - Identify hot paths in your code

2. **Analyze Memory**
   - View allocation patterns
   - Find memory leaks

3. **Compare Profiles**
   - Before/after optimizations
   - Different time periods
   - Different endpoints

4. **Create Dashboards**
   - Combine with metrics and traces
   - Build performance overview
   - Set up alerts

## References

- [Flame Graph Interpretation](https://www.brendangregg.com/flamegraphs.html)
- [Grafana Pyroscope Plugin](https://grafana.com/docs/grafana/latest/datasources/grafana-pyroscope/)
- [Using Pyroscope in Grafana](https://grafana.com/docs/pyroscope/latest/view-and-analyze-profile-data/profiling-in-grafana/)
