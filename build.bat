@echo off
echo ==============================================
echo   Interview Assistant - Build Script
echo ==============================================

echo.
echo Restoring NuGet packages...
dotnet restore

if errorlevel 1 (
    echo ERROR: Failed to restore packages
    pause
    exit /b 1
)

echo.
echo Building solution...
dotnet build --configuration Release --no-restore

if errorlevel 1 (
    echo ERROR: Build failed
    pause
    exit /b 1
)

echo.
echo Running tests...
dotnet test --configuration Release --no-build --verbosity minimal

if errorlevel 1 (
    echo WARNING: Some tests failed
)

echo.
echo ==============================================
echo   Build completed successfully!
echo ==============================================
echo.
echo To run the application:
echo   dotnet run --project src\InterviewAssistant.Presentation
echo.

pause
