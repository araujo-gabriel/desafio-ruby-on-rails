#!/bin/bash

# ByCoders CNAB Challenge - Test Runner Script
# This script runs all unit tests for the application

echo "================================================"
echo "  ByCoders CNAB Challenge - Running Tests"
echo "================================================"
echo ""

# Navigate to the test project directory
cd "$(dirname "$0")/ByCoders.Challenge.Tests"

# Check if dotnet is installed
if ! command -v dotnet &> /dev/null; then
    echo "❌ Error: .NET SDK is not installed or not in PATH"
    echo "Please install .NET SDK 9.0 or higher from:"
    echo "https://dotnet.microsoft.com/download"
    exit 1
fi

echo "🔨 Building test project..."
dotnet build --configuration Release

if [ $? -ne 0 ]; then
    echo ""
    echo "❌ Build failed. Please fix the errors and try again."
    exit 1
fi

echo ""
echo "🧪 Running tests..."
echo ""

dotnet test --no-build --configuration Release --logger "console;verbosity=normal"

if [ $? -eq 0 ]; then
    echo ""
    echo "================================================"
    echo "  ✅ All tests passed successfully!"
    echo "================================================"
else
    echo ""
    echo "================================================"
    echo "  ❌ Some tests failed. Please review the output."
    echo "================================================"
    exit 1
fi

