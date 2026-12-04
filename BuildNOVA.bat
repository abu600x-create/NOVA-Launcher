@echo off
setlocal
cd /d "%~dp0"

echo ========================================
echo        NOVA Launcher 0.5.0 - Windows build
echo ========================================
echo.

echo Running NOVA UI layout tests...
dotnet run --project ".\NovaRobloxLauncher.csproj" --configuration Release --no-launch-profile -- --layout-self-test
if errorlevel 1 (
    echo.
    echo UI layout test failed. Check the NOVA-UI-Layout-Test.txt report in the temp folder.
    pause
    exit /b 1
)

echo.
echo Publishing Windows x64 executable...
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