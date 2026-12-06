@echo off
setlocal
cd /d "%~dp0"

dotnet --version >nul 2>nul
if errorlevel 1 (
    echo .NET SDK not found.
    echo Install the .NET SDK, then run build.cmd again.
    echo https://dotnet.microsoft.com/download
    pause
    exit /b 1
)

echo Building DeStrazh for .NET Framework 3.5...
dotnet build "DeStrazh.csproj" -c Release --nologo
set BUILD_RESULT=%ERRORLEVEL%

if not "%BUILD_RESULT%"=="0" (
    echo.
    echo Build failed.
    pause
    exit /b %BUILD_RESULT%
)

echo.
echo Build succeeded.
echo Executable: bin\Release\net35\DeStrazh.exe
pause
exit /b 0
