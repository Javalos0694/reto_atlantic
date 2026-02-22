@echo off
REM Ejecuta run-infra.ps1 con PowerShell (para evitar "Seleccione una aplicación para abrir .ps1")
cd /d "%~dp0"
powershell -ExecutionPolicy Bypass -File "%~dp0run-infra.ps1"
pause
