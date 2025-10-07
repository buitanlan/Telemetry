# Pyroscope Setup for .NET TodoApi

This folder contains documentation for the Pyroscope continuous profiling integration.

## Quick Start

1. **Start the services**:
   ```bash
   docker-compose up -d --build
   ```

2. **Access Pyroscope UI**:
   - URL: http://localhost:4040
   - No authentication required in development mode

3. **Access via Grafana**:
   - URL: http://localhost:3000
   - Username: `admin`
   - Password: `admin`
   - Navigate to Explore → Select "Pyroscope" data source

4. **Generate some traffic**:
   ```bash
   # Use the included traffic generation script
   .\scripts\generate-traffic.ps1
   ```

5. **View profiles**:
   - In Pyroscope UI: Select "todoapi" application
   - Choose profile type (cpu, alloc_objects, alloc_space, contention, exceptions)
   - Explore the flame graph

## What Gets Profiled

- **CPU**: Method execution time
- **Allocations**: Memory allocation patterns
- **Contention**: Lock and synchronization issues
- **Exceptions**: Exception throwing patterns

## Profiler Configuration

The profiler is configured via environment variables in `docker-compose.yml`:

```yaml
PYROSCOPE_APPLICATION_NAME: "todoapi"
PYROSCOPE_SERVER_ADDRESS: "http://pyroscope:4040"
PYROSCOPE_PROFILING_ENABLED: "1"
PYROSCOPE_PROFILING_ALLOCATION_ENABLED: "true"
PYROSCOPE_PROFILING_CONTENTION_ENABLED: "true"
PYROSCOPE_PROFILING_EXCEPTION_ENABLED: "true"
PYROSCOPE_LABELS: "environment=development,version=1.0.0"
```

## No Code Changes Required

The Pyroscope .NET profiler uses the CLR Profiling API to attach to the .NET runtime automatically. No application code changes are needed.

## Troubleshooting

### Check if profiler is loaded
```bash
docker logs todo-api 2>&1 | grep -i pyroscope
```

### Verify Pyroscope is receiving data
```bash
curl http://localhost:4040/api/apps
```

Should return:
```json
["todoapi"]
```

### Check profiler status
Look for log messages indicating profiler attachment when the container starts.

## Learn More

See [README.md](./README.md) for detailed documentation on:
- Understanding flame graphs
- Querying profiles
- Integration with Grafana
- Production best practices
