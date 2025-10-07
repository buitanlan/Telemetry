#!/bin/bash

# Script to generate test traffic for the Todo API
# This helps populate metrics and traces for demonstration

BASE_URL="http://localhost:8080"
NUM_REQUESTS=${1:-20}

echo "Generating $NUM_REQUESTS test requests to Todo API..."
echo "Base URL: $BASE_URL"
echo ""

# Create todos
echo "Creating todos..."
for i in $(seq 1 $NUM_REQUESTS); do
    title="Test Todo $i"
    description="This is a test todo created at $(date)"
    
    response=$(curl -s -X POST "$BASE_URL/api/todos" \
        -H "Content-Type: application/json" \
        -d "{\"title\":\"$title\",\"description\":\"$description\"}")
    
    id=$(echo $response | grep -oP '"id":\K[0-9]+')
    echo "  Created todo $i with ID: $id"
    
    sleep 0.5
done

echo ""
echo "Getting all todos..."
curl -s "$BASE_URL/api/todos" | head -n 5
echo "..."

echo ""
echo "Updating random todos..."
for i in $(seq 1 5); do
    random_id=$((1 + $RANDOM % $NUM_REQUESTS))
    curl -s -X PUT "$BASE_URL/api/todos/$random_id" \
        -H "Content-Type: application/json" \
        -d '{"isCompleted":true}' > /dev/null
    echo "  Marked todo $random_id as completed"
    sleep 0.3
done

echo ""
echo "Deleting a few todos..."
for i in $(seq 1 3); do
    random_id=$((1 + $RANDOM % $NUM_REQUESTS))
    curl -s -X DELETE "$BASE_URL/api/todos/$random_id" > /dev/null
    echo "  Deleted todo $random_id"
    sleep 0.3
done

echo ""
echo "Traffic generation complete!"
echo "View metrics at: http://localhost:3000"
echo "View traces in Grafana Explore with Tempo data source"

