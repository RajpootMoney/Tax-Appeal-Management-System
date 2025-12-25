# PowerShell script to set up Tax Appeal Platform on IIS
# Run this script as Administrator

# Check if running as Administrator
$isAdmin = ([Security.Principal.WindowsPrincipal] [Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
if (-not $isAdmin) {
    Write-Host "This script must be run as Administrator!" -ForegroundColor Red
    Write-Host "Right-click PowerShell and select 'Run as Administrator'" -ForegroundColor Yellow
    exit 1
}

# Configuration
$siteName = "TaxAppealPlatform"
$appPoolName = "TaxAppealPlatformAppPool"
$publishPath = Join-Path $PSScriptRoot "publish"
$port = 8080
$binding = "http://*:$port"

# Check if publish folder exists
if (-not (Test-Path $publishPath)) {
    Write-Host "Publish folder not found at: $publishPath" -ForegroundColor Red
    Write-Host "Please run 'dotnet publish' first." -ForegroundColor Yellow
    exit 1
}

# Import WebAdministration module
Import-Module WebAdministration -ErrorAction SilentlyContinue
if (-not (Get-Module WebAdministration)) {
    Write-Host "WebAdministration module not found. Installing IIS..." -ForegroundColor Yellow
    Enable-WindowsOptionalFeature -Online -FeatureName IIS-WebServerRole, IIS-WebServer, IIS-CommonHttpFeatures, IIS-HttpErrors, IIS-ApplicationInit, IIS-HealthAndDiagnostics, IIS-HttpLogging, IIS-Security, IIS-RequestFiltering, IIS-Performance, IIS-HttpCompressionStatic, IIS-HttpCompressionDynamic, IIS-WebServerManagementTools, IIS-ManagementConsole, IIS-IIS6ManagementCompatibility, IIS-Metabase -All
    Import-Module WebAdministration
}

# Check if ASP.NET Core Hosting Bundle is installed
$hostingBundlePath = "C:\Program Files\dotnet\shared\Microsoft.AspNetCore.App"
if (-not (Test-Path $hostingBundlePath)) {
    Write-Host "ASP.NET Core Hosting Bundle may not be installed." -ForegroundColor Yellow
    Write-Host "Please download and install from: https://dotnet.microsoft.com/download/dotnet/8.0" -ForegroundColor Yellow
    Write-Host "Look for 'Hosting Bundle' in the downloads section." -ForegroundColor Yellow
}

# Remove existing site and app pool if they exist
if (Get-WebSite -Name $siteName -ErrorAction SilentlyContinue) {
    Write-Host "Removing existing website: $siteName" -ForegroundColor Yellow
    Remove-WebSite -Name $siteName
}

if (Get-IISAppPool -Name $appPoolName -ErrorAction SilentlyContinue) {
    Write-Host "Removing existing application pool: $appPoolName" -ForegroundColor Yellow
    Remove-WebAppPool -Name $appPoolName
}

# Create Application Pool
Write-Host "Creating application pool: $appPoolName" -ForegroundColor Green
New-WebAppPool -Name $appPoolName -Force
Set-ItemProperty -Path "IIS:\AppPools\$appPoolName" -Name managedRuntimeVersion -Value ""
Set-ItemProperty -Path "IIS:\AppPools\$appPoolName" -Name enable32BitAppOnWin64 -Value $false
Set-ItemProperty -Path "IIS:\AppPools\$appPoolName" -Name processModel.identityType -Value "ApplicationPoolIdentity"

# Start Application Pool
Start-WebAppPool -Name $appPoolName

# Create Website
Write-Host "Creating website: $siteName" -ForegroundColor Green
New-WebSite -Name $siteName `
    -Port $port `
    -PhysicalPath $publishPath `
    -ApplicationPool $appPoolName `
    -Force

# Set website bindings
Set-ItemProperty -Path "IIS:\Sites\$siteName" -Name bindings -Value @{protocol="http";bindingInformation="*:$port`:"}

# Configure permissions
Write-Host "Setting folder permissions..." -ForegroundColor Green
$acl = Get-Acl $publishPath
$permission = "IIS AppPool\$appPoolName", "Read,Write,Modify", "ContainerInherit,ObjectInherit", "None", "Allow"
$accessRule = New-Object System.Security.AccessControl.FileSystemAccessRule $permission
$acl.SetAccessRule($accessRule)
Set-Acl $publishPath $acl

# Create logs directory if it doesn't exist
$logsPath = Join-Path $publishPath "logs"
if (-not (Test-Path $logsPath)) {
    New-Item -ItemType Directory -Path $logsPath -Force | Out-Null
}

# Grant permissions to logs directory
$logsAcl = Get-Acl $logsPath
$logsAcl.SetAccessRule($accessRule)
Set-Acl $logsPath $logsAcl

Write-Host ""
Write-Host "========================================" -ForegroundColor Green
Write-Host "IIS Setup Complete!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host "Website Name: $siteName" -ForegroundColor Cyan
Write-Host "Application Pool: $appPoolName" -ForegroundColor Cyan
Write-Host "URL: http://localhost:$port" -ForegroundColor Cyan
Write-Host "Physical Path: $publishPath" -ForegroundColor Cyan
Write-Host ""
Write-Host "You can now access the application at:" -ForegroundColor Yellow
Write-Host "  http://localhost:$port" -ForegroundColor White
Write-Host ""
Write-Host "To manage IIS, open IIS Manager (inetmgr)" -ForegroundColor Yellow
Write-Host "Or use: Get-Website -Name $siteName" -ForegroundColor Yellow

