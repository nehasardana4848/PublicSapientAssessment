# Run PharmacyApp
Write-Host "Publishing PharmacyApp..."
dotnet publish "$PSScriptRoot\PharmacyApp.csproj" -o "C:\Windows\Temp\PharmacyApp"
Write-Host ""
Write-Host "Starting PharmacyApp on http://localhost:5000 ..."
Write-Host "Press Ctrl+C to stop."
dotnet "C:\Windows\Temp\PharmacyApp\PharmacyApp.dll" --urls "http://localhost:5000"
