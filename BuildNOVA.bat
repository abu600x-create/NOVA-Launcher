@echo off
setlocal
cd /d "%~dp0"

echo ========================================
echo        NOVA Launcher - Windows build
echo ========================================
echo.

dotnet publish ".\NovaRobloxLauncher.csproj" -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -o ".\publish"
if errorlevel 1 (
    echo.
    echo Build failed. Install the .NET 10 SDK and try again.
    pause
    exit /b 1
)

echo.
echo Build complete: %~dp0publish\NOVA Launcher.exe
pause
