@echo off
echo ==============================================
echo   Manual GitHub Setup - Step by Step
echo ==============================================

echo.
echo STEP 1: Create GitHub Repository
echo ================================
echo 1. Open browser and go to: https://github.com/new
echo 2. Repository name: InterviewAssistant
echo 3. Description: Windows application for interview assistance with AI-powered features
echo 4. Select Public or Private (your choice)
echo 5. DO NOT check any boxes (README, .gitignore, license already exist)
echo 6. Click "Create repository"
echo.
pause

echo.
echo STEP 2: Get your repository URL
echo ===============================
echo After creating repository, GitHub will show you commands like:
echo   git remote add origin https://github.com/YOURUSERNAME/InterviewAssistant.git
echo.
echo Copy the URL from GitHub page and paste it below:
set /p REPO_URL="Enter your repository URL: "

echo.
echo STEP 3: Connect and push to GitHub
echo ==================================
echo Running commands...

echo Adding remote origin...
git remote add origin %REPO_URL%

echo Setting main branch...
git branch -M main

echo Pushing to GitHub...
git push -u origin main

if errorlevel 1 (
    echo.
    echo ERROR: Push failed. This might be because:
    echo 1. Git is not installed
    echo 2. Repository URL is incorrect
    echo 3. Authentication is required
    echo.
    echo Please run these commands manually:
    echo   git remote add origin %REPO_URL%
    echo   git branch -M main  
    echo   git push -u origin main
    echo.
) else (
    echo.
    echo ==============================================
    echo   SUCCESS! Repository pushed to GitHub
    echo ==============================================
    echo.
    echo Your repository is now available at:
    echo %REPO_URL%
    echo.
)

pause
