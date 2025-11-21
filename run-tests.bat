@echo off
REM ByCoders CNAB Challenge - Test Runner Script
REM This script runs all unit tests for the application

echo ================================================
echo   ByCoders CNAB Challenge - Running Tests
echo ================================================
echo.

cd /d "%~dp0ByCoders.Challenge.Tests"

REM Check if dotnet is installed
where dotnet >nul 2>nul
if %ERRORLEVEL% neq 0 (
    echo ERROR: .NET SDK is not installed or not in PATH
    echo Please install .NET SDK 9.0 or higher from:
    echo https://dotnet.microsoft.com/download
    exit /b 1
)

echo Building test project...
dotnet build --configuration Release

if %ERRORLEVEL% neq 0 (
    echo.
    echo Build failed. Please fix the errors and try again.
    exit /b 1
)

echo.
echo Running tests...
echo.

dotnet test --no-build --configuration Release --logger "console;verbosity=normal"

if %ERRORLEVEL% equ 0 (
    echo.
    echo ================================================
    echo   All tests passed successfully!
    echo ================================================
) else (
    echo.
    echo ================================================
    echo   Some tests failed. Please review the output.
    echo ================================================
    exit /b 1
)

