@echo off
cd /d "%~dp0"
dotnet clean Teikin40331Labs.sln
dotnet build Teikin40331Labs.sln
pause
