# IIS Setup Guide for Tax Appeal Platform

## Prerequisites

1. **IIS must be installed** on Windows
2. **ASP.NET Core Hosting Bundle 8.0** must be installed
   - Download from: https://dotnet.microsoft.com/download/dotnet/8.0
   - Look for "Hosting Bundle" in the downloads section
   - This includes the .NET runtime and IIS module (ANCM)

## Quick Setup (Automated)

1. **Open PowerShell as Administrator** (Right-click → Run as Administrator)

2. **Navigate to the project directory:**
   ```powershell
   cd "C:\Users\DOTNET\Documents\Downloads\MVC"
   ```

3. **Run the setup script:**
   ```powershell
   .\setup-iis.ps1
   ```

4. **Access the application:**
   - Open browser and navigate to: `http://localhost:8080`

## Manual Setup

If you prefer to set up IIS manually:

### Step 1: Install IIS (if not already installed)

1. Open "Turn Windows features on or off"
2. Enable:
   - Internet Information Services
   - World Wide Web Services
   - Application Development Features → ASP.NET (if needed)
   - Management Tools → IIS Management Console

### Step 2: Install ASP.NET Core Hosting Bundle

1. Download from: https://dotnet.microsoft.com/download/dotnet/8.0
2. Install the Hosting Bundle (includes .NET runtime and ANCM)

### Step 3: Create Application Pool

1. Open IIS Manager (`inetmgr`)
2. Right-click "Application Pools" → "Add Application Pool"
3. Name: `TaxAppealPlatformAppPool`
4. .NET CLR Version: **No Managed Code** (important for ASP.NET Core)
5. Managed Pipeline Mode: Integrated
6. Click OK

### Step 4: Configure Application Pool

1. Select the application pool
2. Click "Advanced Settings"
3. Set:
   - **Process Model → Identity**: ApplicationPoolIdentity (default)
   - **General → Start Mode**: AlwaysRunning (optional)

### Step 5: Create Website

1. Right-click "Sites" → "Add Website"
2. Site name: `TaxAppealPlatform`
3. Application pool: `TaxAppealPlatformAppPool`
4. Physical path: `C:\Users\DOTNET\Documents\Downloads\MVC\publish`
5. Binding:
   - Type: http
   - IP address: All Unassigned
   - Port: 8080 (or your preferred port)
   - Host name: (leave empty)
6. Click OK

### Step 6: Set Permissions

1. Right-click the `publish` folder → Properties → Security
2. Click "Edit" → "Add"
3. Enter: `IIS AppPool\TaxAppealPlatformAppPool`
4. Grant: **Read**, **Write**, **Modify** permissions
5. Click OK

### Step 7: Create Logs Directory

1. Create a `logs` folder inside the `publish` directory if it doesn't exist
2. Grant the same permissions to the `logs` folder

### Step 8: Verify web.config

Ensure `publish\web.config` exists and contains:
```xml
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <location path="." inheritInChildApplications="false">
    <system.webServer>
      <handlers>
        <add name="aspNetCore" path="*" verb="*" modules="AspNetCoreModuleV2" resourceType="Unspecified" />
      </handlers>
      <aspNetCore processPath="dotnet" 
                  arguments=".\TaxAppealPlatform.Presentation.dll" 
                  stdoutLogEnabled="true" 
                  stdoutLogFile=".\logs\stdout" 
                  hostingModel="inprocess">
        <environmentVariables>
          <environmentVariable name="ASPNETCORE_ENVIRONMENT" value="Production" />
        </environmentVariables>
      </aspNetCore>
    </system.webServer>
  </location>
</configuration>
```

### Step 9: Start the Website

1. In IIS Manager, select the website
2. Click "Start" in the Actions panel (or right-click → Manage Website → Start)

### Step 10: Test the Application

1. Open browser: `http://localhost:8080`
2. The application should load

## Troubleshooting

### Application won't start

1. **Check Application Pool Status:**
   - In IIS Manager, check if the app pool is "Started"
   - If stopped, right-click → Start

2. **Check Event Viewer:**
   - Windows Logs → Application
   - Look for errors related to the application

3. **Check stdout logs:**
   - Check `publish\logs\stdout` folder for error logs

4. **Verify Hosting Bundle:**
   - Ensure ASP.NET Core Hosting Bundle 8.0 is installed
   - Check: `C:\Program Files\dotnet\shared\Microsoft.AspNetCore.App`

5. **Check Permissions:**
   - Ensure `IIS AppPool\TaxAppealPlatformAppPool` has Read/Write access to the publish folder

### 500.30 Error (In-Process Start Failure)

- Verify ASP.NET Core Hosting Bundle is installed
- Check that the application pool is set to "No Managed Code"
- Review stdout logs in `publish\logs\stdout`

### 502.5 Error (Process Failure)

- Check that `TaxAppealPlatform.Presentation.dll` exists in the publish folder
- Verify .NET 8.0 runtime is installed
- Check stdout logs for detailed error messages

### Database Issues

- The SQLite database (`taxappeal.db`) will be created automatically in the publish folder
- Ensure the application pool identity has write permissions to the publish folder
- Check connection string in `appsettings.json`

## Updating the Application

When you make changes:

1. **Publish the application:**
   ```powershell
   dotnet publish TaxAppealPlatform.Presentation/TaxAppealPlatform.Presentation.csproj -c Release -o ./publish
   ```

2. **Restart the Application Pool:**
   - In IIS Manager, select the application pool
   - Click "Recycle" in the Actions panel

3. **Or restart the website:**
   - Right-click the website → Manage Website → Restart

## Configuration

### Change Port

1. In IIS Manager, select the website
2. Click "Bindings" in the Actions panel
3. Edit the http binding
4. Change the port number
5. Click OK

### Change Environment

Edit `publish\web.config` and change:
```xml
<environmentVariable name="ASPNETCORE_ENVIRONMENT" value="Development" />
```

### Connection String

Edit `publish\appsettings.json` to change the database connection string.

## Security Notes

- For production, consider:
  - Using HTTPS (SSL certificate)
  - Changing default admin credentials
  - Setting up proper firewall rules
  - Using a dedicated service account instead of ApplicationPoolIdentity
  - Configuring proper logging and monitoring

