try {
    $response = Invoke-WebRequest -Uri "http://localhost:5100/api/products" -ErrorAction Stop
    Write-Output $response.Content
} catch {
    $stream = $_.Exception.Response.GetResponseStream()
    $reader = New-Object System.IO.StreamReader($stream)
    $errorBody = $reader.ReadToEnd()
    Write-Output $errorBody
}
