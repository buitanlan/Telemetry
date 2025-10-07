# Script to generate test traffic for the Todo API
# This helps populate metrics and traces for demonstration

param(
    [int]$NumRequests = 20,
    [string]$BaseUrl = "http://localhost:8080"
)

Write-Host "Generating $NumRequests test requests to Todo API..." -ForegroundColor Green
Write-Host "Base URL: $BaseUrl"
Write-Host ""

# Create todos
Write-Host "Creating todos..." -ForegroundColor Yellow
$createdIds = @()

for ($i = 1; $i -le $NumRequests; $i++) {
    $body = @{
        title       = "Test Todo $i"
        description = "This is a test todo created at $(Get-Date)"
    } | ConvertTo-Json

    try {
        $response = Invoke-RestMethod -Uri "$BaseUrl/api/todos" `
            -Method Post `
            -Body $body `
            -ContentType "application/json" `
            -ErrorAction Stop

        $createdIds += $response.id
        Write-Host "  Created todo $i with ID: $($response.id)" -ForegroundColor Gray
        Start-Sleep -Milliseconds 500
    }
    catch {
        Write-Host "  Failed to create todo $i : $_" -ForegroundColor Red
    }
}

Write-Host ""
Write-Host "Getting all todos..." -ForegroundColor Yellow
try {
    $todos = Invoke-RestMethod -Uri "$BaseUrl/api/todos"
    Write-Host "  Total todos: $($todos.Count)" -ForegroundColor Gray
}
catch {
    Write-Host "  Failed to get todos: $_" -ForegroundColor Red
}

Write-Host ""
Write-Host "Updating random todos..." -ForegroundColor Yellow
for ($i = 1; $i -le 5; $i++) {
    if ($createdIds.Count -gt 0) {
        $randomId = $createdIds | Get-Random
        $updateBody = @{
            isCompleted = $true
        } | ConvertTo-Json

        try {
            Invoke-RestMethod -Uri "$BaseUrl/api/todos/$randomId" `
                -Method Put `
                -Body $updateBody `
                -ContentType "application/json" `
                -ErrorAction Stop | Out-Null
            
            Write-Host "  Marked todo $randomId as completed" -ForegroundColor Gray
            Start-Sleep -Milliseconds 300
        }
        catch {
            Write-Host "  Failed to update todo $randomId : $_" -ForegroundColor Red
        }
    }
}

Write-Host ""
Write-Host "Deleting a few todos..." -ForegroundColor Yellow
for ($i = 1; $i -le 3; $i++) {
    if ($createdIds.Count -gt 0) {
        $randomId = $createdIds | Get-Random
        
        try {
            Invoke-RestMethod -Uri "$BaseUrl/api/todos/$randomId" `
                -Method Delete `
                -ErrorAction Stop | Out-Null
            
            Write-Host "  Deleted todo $randomId" -ForegroundColor Gray
            Start-Sleep -Milliseconds 300
        }
        catch {
            Write-Host "  Failed to delete todo $randomId : $_" -ForegroundColor Red
        }
    }
}

Write-Host ""
Write-Host "Traffic generation complete!" -ForegroundColor Green
Write-Host "View metrics at: http://localhost:3000" -ForegroundColor Cyan
Write-Host "View traces in Grafana Explore with Tempo data source" -ForegroundColor Cyan

