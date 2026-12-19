@echo off
chcp 65001 >nul
setlocal
title Crystal Visuals - Build
cd /d "%~dp0"

echo ==========================================
echo          CRYSTAL VISUALS BUILD
echo ==========================================
echo.

where dotnet >nul 2>nul
if errorlevel 1 (
  echo [ERROR] .NET SDK not found.
  echo Install .NET 8 SDK for Windows:
  echo https://dotnet.microsoft.com/download/dotnet/8.0
  echo Then reopen this file.
  echo.
  pause
  exit /b 1
)

if not exist "CrystalVisuals\CrystalVisuals.csproj" (
  echo [ERROR] CrystalVisuals\CrystalVisuals.csproj was not found.
  echo Make sure build.bat is in the extracted project root.
  echo.
  pause
  exit /b 1
)

echo [1/2] Restoring project...
dotnet restore "CrystalVisuals\CrystalVisuals.csproj"
if errorlevel 1 goto failed

echo.
echo [2/2] Publishing Windows x64 application...
dotnet publish "CrystalVisuals\CrystalVisuals.csproj" -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o "publish"
if errorlevel 1 goto failed

echo.
echo ==========================================
echo BUILD SUCCESSFUL
echo EXE: %~dp0publish\CrystalVisuals.exe
echo ==========================================
echo.
pause
exit /b 0

:failed
echo.
echo [ERROR] Build failed. Read the error messages above.
echo.
pause
exit /b 1
