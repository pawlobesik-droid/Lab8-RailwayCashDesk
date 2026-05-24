@echo off
if /i "%~1"=="--inside" goto run
start "Lab8 Demo" cmd /k ""%~f0" --inside"
exit /b

:run
chcp 65001 > nul
cd /d "%~dp0"
set "OUT=.run\Lab8Demo_%RANDOM%%RANDOM%"
dotnet build "Lab8.Demo\Lab8.Demo.csproj" -o "%OUT%"
if errorlevel 1 pause & exit /b 1
dotnet "%OUT%\Lab8.Demo.dll"
pause
