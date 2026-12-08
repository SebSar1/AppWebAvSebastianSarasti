@echo off
title Iniciar SQL Server - Examen Sarasti
color 0E

net session >nul 2>&1
if not "%errorlevel%"=="0" (
    echo Solicitando permisos de administrador...
    powershell -NoProfile -Command "Start-Process -FilePath '%~f0' -Verb RunAs"
    exit /b
)

echo ============================================
echo   Iniciando SQL Server (instancia MSSQLSERVER)
echo ============================================
echo.

net start MSSQLSERVER

echo.
echo --- Estado del servicio ---
sc query MSSQLSERVER | findstr /C:"STATE"

echo.
echo Si dice RUNNING, ya puedes volver a Visual Studio y recargar la pagina.
echo.
pause
