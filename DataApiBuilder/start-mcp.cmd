@echo off
rem Run from this folder so DAB finds the .env file with the connection string
cd /d "%~dp0"
"%USERPROFILE%\.dotnet\tools\dab.cmd" start --mcp-stdio
