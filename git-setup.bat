@echo off
echo ==============================================
echo   Interview Assistant - Git Setup
echo ==============================================

echo.
echo Checking Git installation...
git --version >nul 2>&1
if errorlevel 1 (
    echo ERROR: Git is not installed
    echo Please install Git from: https://git-scm.com/download/win
    pause
    exit /b 1
) else (
    echo Git is installed
)

echo.
echo Initializing Git repository...
git init

echo.
echo Configuring Git (if not already configured)...
git config user.name >nul 2>&1
if errorlevel 1 (
    set /p USERNAME="Enter your Git username: "
    git config user.name "%USERNAME%"
)

git config user.email >nul 2>&1
if errorlevel 1 (
    set /p EMAIL="Enter your Git email: "
    git config user.email "%EMAIL%"
)

echo.
echo Adding files to Git...
git add .

echo.
echo Creating initial commit...
git commit -m "Initial commit: Interview Assistant project with Clean Architecture

Features:
- Clean Architecture implementation (.NET 8)
- WinUI 3 modern interface
- Audio capture with NAudio
- Speech-to-Text with Azure Cognitive Services
- AI Assistant with OpenAI GPT-4
- Screen capture for live coding assistance
- Comprehensive logging with Serilog
- Unit tests with xUnit

Project structure:
- Domain: Business logic and entities
- Application: Application services and DTOs
- Infrastructure: External service implementations
- Presentation: WinUI 3 user interface

Ready for development and API key configuration."

echo.
echo ==============================================
echo   Git repository created successfully!
echo ==============================================
echo.
echo Next steps:
echo   1. Create repository on GitHub/GitLab
echo   2. Add remote origin:
echo      git remote add origin https://github.com/yourusername/InterviewAssistant.git
echo   3. Push to remote:
echo      git branch -M main
echo      git push -u origin main
echo.
echo Current status:
git status --short

pause
