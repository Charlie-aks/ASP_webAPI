$registerBody = @{
    username = "testuser"
    password = "testuser123"
} | ConvertTo-Json

try {
    Invoke-RestMethod -Uri "http://localhost:5100/api/auth/register" -Method Post -Body $registerBody -ContentType "application/json"
    Write-Output "Registered testuser"
} catch {}

$loginBody = @{
    username = "testuser"
    password = "testuser123"
} | ConvertTo-Json

try {
    $loginResponse = Invoke-RestMethod -Uri "http://localhost:5100/api/auth/login" -Method Post -Body $loginBody -ContentType "application/json"
    $token = $loginResponse.token
    Write-Output "Got Token for testuser: $token"

    $productBody = @{
        name = "Test Product 2"
        price = 200
        description = "Test"
        categoryId = 1
    } | ConvertTo-Json

    $headers = @{
        Authorization = "Bearer $token"
    }

    $postResponse = Invoke-RestMethod -Uri "http://localhost:5100/api/products" -Method Post -Body $productBody -ContentType "application/json" -Headers $headers
    Write-Output "Post Result:"
    Write-Output $postResponse
} catch {
    Write-Output "Error: $($_.Exception.Message)"
    if ($_.Exception.Response) {
        $stream = $_.Exception.Response.GetResponseStream()
        $reader = New-Object System.IO.StreamReader($stream)
        Write-Output "Response Body: $($reader.ReadToEnd())"
    }
}
