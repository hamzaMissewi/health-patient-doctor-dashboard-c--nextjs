@echo off
REM Healthcare App Backend Startup Script

echo ========================================
echo Healthcare App - Backend Startup
echo ========================================
echo.

setlocal enabledelayedexpansion

REM Check if dotnet is installed
dotnet --version >nul 2>&1
if errorlevel 1 (
    echo ERROR: .NET SDK is not installed or not in PATH
    exit /b 1
)

REM Set project paths
set PROJECT_ROOT=%~dp0
set API_PROJECT=%PROJECT_ROOT%src\Backend\Presentation\HealthcareApp.API
set SLN_FILE=%PROJECT_ROOT%HealthcareApp.sln

echo Project Root: %PROJECT_ROOT%
echo API Project: %API_PROJECT%
echo.

REM Check if solution file exists
if not exist "%SLN_FILE%" (
    echo ERROR: Solution file not found at %SLN_FILE%
    exit /b 1
)

REM Restore packages
echo Restoring NuGet packages...
call dotnet restore "%SLN_FILE%"
if errorlevel 1 (
    echo ERROR: Failed to restore packages
    exit /b 1
)
echo [OK] Packages restored
echo.

REM Build solution
echo Building solution...
call dotnet build "%SLN_FILE%" -c Debug
if errorlevel 1 (
    echo ERROR: Build failed
    exit /b 1
)
echo [OK] Solution built successfully
echo.

REM Run the API project
echo Starting Healthcare App API...
echo API will be available at: https://localhost:5001 or http://localhost:5000
echo.
echo Press Ctrl+C to stop the application
echo.

cd /d "%API_PROJECT%"
call dotnet run

pause

