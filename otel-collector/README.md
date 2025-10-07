# OpenTelemetry Collector

## Overview

The OpenTelemetry Collector is a vendor-agnostic service that receives, processes, and exports telemetry data. It acts as a centralized gateway for all observability data from the TodoApi application.

## Architecture

```
TodoApi (.NET 9)
    │
    ├─ Metrics ──┐
    │            │
    └─ Traces ───┤
                 │
                 ▼
         OTel Collector
         (Process & Route)
                 │
                 ├─ Metrics ──▶ InfluxDB
                 │
                 └─ Traces ───▶ Tempo
```

## Benefits

1. **Decoupling**: Application doesn't need to know about backend systems
2. **Processing**: Batch, filter, transform telemetry before export
3. **Multi-backend**: Send same data to multiple destinations
4. **Resource Management**: Memory limiting, batching for efficiency
5. **Vendor Agnostic**: Easy to switch backends without app changes

## Configuration

The collector is configured via `otel-collector-config.yaml`:

### Receivers
- **OTLP gRPC** (port 4317): Receives telemetry from TodoApi
- **OTLP HTTP** (port 4318): Alternative HTTP endpoint

### Processors
- **batch**: Groups telemetry for efficient export
- **memory_limiter**: Prevents OOM issues
- **resource**: Adds common resource attributes
- **filter**: Allows filtering specific metrics/traces

### Exporters
- **otlp/metrics**: Sends metrics to Telegraf
- **otlp/traces**: Sends traces to Tempo
- **logging**: Debugging output to console
- **prometheus**: Exposes collector's own metrics

### Extensions
- **health_check** (port 13133): Health endpoint for monitoring
- **pprof** (port 1777): Go profiling for performance analysis
- **zpages** (port 55679): Internal diagnostics pages

## Endpoints

| Port  | Protocol | Purpose                        |
|-------|----------|--------------------------------|
| 4317  | gRPC     | OTLP receiver                  |
| 4318  | HTTP     | OTLP receiver                  |
| 8888  | HTTP     | Collector telemetry metrics    |
| 8889  | HTTP     | Prometheus metrics             |
| 13133 | HTTP     | Health check                   |
| 55679 | HTTP     | zPages diagnostics             |

## Health Checks

Check collector health:
```bash
curl http://localhost:13133
```

## Monitoring

View collector's own metrics:
```bash
curl http://localhost:8888/metrics
```

View Prometheus-formatted metrics:
```bash
curl http://localhost:8889/metrics
```

## zPages Diagnostics

Access internal diagnostics at:
- http://localhost:55679/debug/tracez - Active traces
- http://localhost:55679/debug/pipelinez - Pipeline stats
- http://localhost:55679/debug/servicez - Service info
- http://localhost:55679/debug/extensionz - Extension info

## Data Flow

### Traces
1. TodoApi sends trace spans via OTLP to collector:4317
2. Collector applies `memory_limiter` and `resource` processors
3. Batches spans (up to 1024 per batch)
4. Exports to Tempo via OTLP
5. Also logs to console for debugging

### Metrics
1. TodoApi sends metrics via OTLP to collector:4317
2. Collector applies `memory_limiter` and `resource` processors
3. Batches metrics (up to 1024 per batch)
4. Exports to Telegraf via OTLP
5. Also logs to console for debugging

## Performance Tuning

### Batch Processor
- `timeout`: How long to wait before sending batch (10s)
- `send_batch_size`: Preferred batch size (1024)
- `send_batch_max_size`: Maximum batch size (2048)

### Memory Limiter
- `limit_mib`: Soft memory limit (512 MB)
- `spike_limit_mib`: Hard memory limit spike (128 MB)

## Troubleshooting

### Check collector logs
```bash
docker logs todo-otel-collector
```

### Verify collector is receiving data
```bash
# Check the logging exporter output in logs
docker logs todo-otel-collector --tail 50
```

### Test OTLP endpoint
```bash
# Health check
curl http://localhost:13133

# Check if ports are listening
docker exec todo-otel-collector netstat -tuln
```

### Debug mode
To enable debug logging, update `otel-collector-config.yaml`:
```yaml
service:
  telemetry:
    logs:
      level: debug  # Change from 'info' to 'debug'
```

## Advanced Configuration

### Add Sampling
Reduce trace volume by adding tail sampling processor:
```yaml
processors:
  tail_sampling:
    policies:
      - name: error-traces
        type: status_code
        status_code: {status_codes: [ERROR]}
      - name: slow-traces
        type: latency
        latency: {threshold_ms: 1000}
      - name: probabilistic
        type: probabilistic
        probabilistic: {sampling_percentage: 10}
```

### Add Multiple Backends
Send traces to multiple destinations:
```yaml
exporters:
  otlp/tempo:
    endpoint: tempo:4317
  otlp/jaeger:
    endpoint: jaeger:4317
  
service:
  pipelines:
    traces:
      exporters: [otlp/tempo, otlp/jaeger]
```

### Add Metric Transformations
Transform metric names or add labels:
```yaml
processors:
  metricstransform:
    transforms:
      - include: http.server.duration
        action: update
        new_name: http_request_duration_seconds
```

## Production Considerations

1. **High Availability**: Run multiple collector instances
2. **Persistent Queue**: Enable file storage for retry
3. **TLS**: Enable secure connections
4. **Resource Limits**: Tune memory/CPU based on load
5. **Monitoring**: Send collector metrics to monitoring system

## References

- [OpenTelemetry Collector Documentation](https://opentelemetry.io/docs/collector/)
- [Collector Configuration](https://opentelemetry.io/docs/collector/configuration/)
- [Collector Contrib Components](https://github.com/open-telemetry/opentelemetry-collector-contrib)
