-- Create todos table
CREATE TABLE IF NOT EXISTS todos (
    id SERIAL PRIMARY KEY,
    title VARCHAR(255) NOT NULL,
    description TEXT,
    is_completed BOOLEAN DEFAULT FALSE,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    completed_at TIMESTAMP
);
-- Create indexes
CREATE INDEX idx_todos_is_completed ON todos(is_completed);
CREATE INDEX idx_todos_created_at ON todos(created_at DESC);
-- Insert sample data
INSERT INTO todos (title, description, is_completed, created_at)
VALUES (
        'Set up OpenTelemetry',
        'Configure OpenTelemetry for metrics and tracing',
        true,
        CURRENT_TIMESTAMP - INTERVAL '2 days'
    ),
    (
        'Create Docker Compose',
        'Set up all services with Docker Compose',
        true,
        CURRENT_TIMESTAMP - INTERVAL '1 day'
    ),
    (
        'Configure Grafana Dashboards',
        'Create custom dashboards for visualization',
        false,
        CURRENT_TIMESTAMP - INTERVAL '12 hours'
    ),
    (
        'Write API Documentation',
        'Document all API endpoints',
        false,
        CURRENT_TIMESTAMP - INTERVAL '6 hours'
    ),
    (
        'Add Integration Tests',
        'Create comprehensive integration test suite',
        false,
        CURRENT_TIMESTAMP - INTERVAL '3 hours'
    );