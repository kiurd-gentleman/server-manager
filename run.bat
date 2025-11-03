@echo off
echo ========================================
echo Server Manager - Quick Run
echo ========================================
echo.

REM Check if .NET SDK is installed
dotnet --version >nul 2>&1
if errorlevel 1 (
    echo ERROR: .NET SDK is not installed!
    echo Please download and install .NET 8.0 SDK from:
    echo https://dotnet.microsoft.com/download/dotnet/8.0
    echo.
    pause
    exit /b 1
)

echo Starting Server Manager...
echo.
dotnet run

if errorlevel 1 (
    echo.
    echo ERROR: Failed to run application
    pause
)
