@echo off
echo ==============================================
echo   Interview Assistant - Setup Script
echo ==============================================

echo.
echo Checking .NET 8 installation...
dotnet --version | findstr "8.0" >nul
if errorlevel 1 (
    echo ERROR: .NET 8 is not installed
    echo Please install .NET 8 SDK from https://dotnet.microsoft.com/download/dotnet/8.0
    pause
    exit /b 1
) else (
    echo .NET 8 is installed
)

echo.
echo Creating configuration file from template...
if not exist "src\InterviewAssistant.Presentation\appsettings.json" (
    copy "appsettings.json.template" "src\InterviewAssistant.Presentation\appsettings.json"
    echo Configuration file created
    echo.
    echo IMPORTANT: Please edit the following file and add your API keys:
    echo   src\InterviewAssistant.Presentation\appsettings.json
    echo.
    echo You need:
    echo   - Azure Speech Services subscription key and region
    echo   - OpenAI API key
    echo.
) else (
    echo Configuration file already exists
)

echo.
echo Installing project dependencies...
dotnet restore

if errorlevel 1 (
    echo ERROR: Failed to restore packages
    pause
    exit /b 1
)

echo.
echo ==============================================
echo   Setup completed successfully!
echo ==============================================
echo.
echo Next steps:
echo   1. Edit appsettings.json with your API keys
echo   2. Run: dotnet build
echo   3. Run: dotnet run --project src\InterviewAssistant.Presentation
echo.

pause
