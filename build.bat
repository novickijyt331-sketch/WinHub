@echo off
where dotnet >nul 2>nul
if errorlevel 1 (
  echo Install .NET SDK first: https://dotnet.microsoft.com/download
  pause
  exit /b
)
dotnet publish WinHub.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o dist
echo.
echo Done! Your program: dist\WinHub.exe
pause
