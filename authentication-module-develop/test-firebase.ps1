# Firebase Notification Test Script
# This script helps test the Firebase notification implementation

param(
    [string]$BaseUrl = "http://localhost:5001",
    [string]$AuthToken = "",
    [int]$UserId = 1,
    [string]$Topic = "test_topic"
)

Write-Host "Firebase Notification Test Script" -ForegroundColor Green
Write-Host "=================================" -ForegroundColor Green

# Function to make HTTP requests
function Invoke-ApiRequest {
    param(
        [string]$Method,
        [string]$Endpoint,
        [object]$Body = $null,
        [string]$Token = ""
    )
    
    $headers = @{
        "Content-Type" = "application/json"
    }
    
    if ($Token) {
        $headers["Authorization"] = "Bearer $Token"
    }
    
    $uri = "$BaseUrl$Endpoint"
    
    try {
        if ($Body) {
            $jsonBody = $Body | ConvertTo-Json -Depth 10
            $response = Invoke-RestMethod -Uri $uri -Method $Method -Headers $headers -Body $jsonBody
        } else {
            $response = Invoke-RestMethod -Uri $uri -Method $Method -Headers $headers
        }
        
        return $response
    }
    catch {
        Write-Host "Error: $($_.Exception.Message)" -ForegroundColor Red
        return $null
    }
}

# Test 1: Register a test device
Write-Host "`n1. Testing device registration..." -ForegroundColor Yellow
$deviceRegistration = @{
    fcmToken = "test_fcm_token_$(Get-Random)"
    platform = "android"
}

$result = Invoke-ApiRequest -Method "POST" -Endpoint "/api/userdevices/register" -Body $deviceRegistration -Token $AuthToken
if ($result) {
    Write-Host "✓ Device registered successfully" -ForegroundColor Green
} else {
    Write-Host "✗ Device registration failed" -ForegroundColor Red
}

# Test 2: Get user's devices
Write-Host "`n2. Testing get user devices..." -ForegroundColor Yellow
$devices = Invoke-ApiRequest -Method "GET" -Endpoint "/api/userdevices/my-devices" -Token $AuthToken
if ($devices) {
    Write-Host "✓ Found $($devices.Count) devices" -ForegroundColor Green
} else {
    Write-Host "✗ Failed to get devices" -ForegroundColor Red
}

# Test 3: Subscribe to topic
Write-Host "`n3. Testing topic subscription..." -ForegroundColor Yellow
$topicSubscription = @{
    topic = $Topic
}

$result = Invoke-ApiRequest -Method "POST" -Endpoint "/api/firebase/subscribe-to-topic" -Body $topicSubscription -Token $AuthToken
if ($result) {
    Write-Host "✓ Topic subscription successful: $($result.message)" -ForegroundColor Green
} else {
    Write-Host "✗ Topic subscription failed" -ForegroundColor Red
}

# Test 4: Send notification to user (if admin token provided)
if ($AuthToken) {
    Write-Host "`n4. Testing send notification to user..." -ForegroundColor Yellow
    $notification = @{
        userId = $UserId
        title = "Test Notification"
        body = "This is a test notification from PowerShell script"
        data = @{
            action = "test_action"
            timestamp = (Get-Date).ToString("yyyy-MM-ddTHH:mm:ssZ")
        }
    }
    
    $result = Invoke-ApiRequest -Method "POST" -Endpoint "/api/firebase/send-to-user" -Body $notification -Token $AuthToken
    if ($result) {
        Write-Host "✓ Notification sent successfully: $($result.message)" -ForegroundColor Green
    } else {
        Write-Host "✗ Failed to send notification" -ForegroundColor Red
    }
}

# Test 5: Send topic notification (if admin token provided)
if ($AuthToken) {
    Write-Host "`n5. Testing send topic notification..." -ForegroundColor Yellow
    $topicNotification = @{
        topic = $Topic
        title = "Topic Test Notification"
        body = "This is a test topic notification"
        data = @{
            action = "topic_test"
            timestamp = (Get-Date).ToString("yyyy-MM-ddTHH:mm:ssZ")
        }
    }
    
    $result = Invoke-ApiRequest -Method "POST" -Endpoint "/api/firebase/send-to-topic" -Body $topicNotification -Token $AuthToken
    if ($result) {
        Write-Host "✓ Topic notification sent successfully: $($result.message)" -ForegroundColor Green
    } else {
        Write-Host "✗ Failed to send topic notification" -ForegroundColor Red
    }
}

# Test 6: Get notification stats
Write-Host "`n6. Testing notification statistics..." -ForegroundColor Yellow
$stats = Invoke-ApiRequest -Method "GET" -Endpoint "/api/firebase/stats" -Token $AuthToken
if ($stats) {
    Write-Host "✓ Statistics retrieved:" -ForegroundColor Green
    Write-Host "  - Total devices: $($stats.totalDevices)" -ForegroundColor Cyan
    foreach ($platform in $stats.platformStats) {
        Write-Host "  - $($platform.Platform): $($platform.Count)" -ForegroundColor Cyan
    }
} else {
    Write-Host "✗ Failed to get statistics" -ForegroundColor Red
}

Write-Host "`nTest completed!" -ForegroundColor Green
Write-Host "Note: Make sure FirebaseServerKey is configured in environment variables" -ForegroundColor Yellow
