@echo off
setlocal

rem Build Close the Gap and package it for Unity Mod Manager.
rem
rem Usage:
rem   set WrathPath=C:\Games\Pathfinder Wrath of the Righteous - Enhanced Edition
rem   build.bat
rem   build.bat -Install
rem
rem WrathPath must point to the game folder that contains Wrath_Data.

if "%WrathPath%"=="" (
    echo WrathPath is not set.
    echo Set it to the game folder containing Wrath_Data, for example:
    echo   set WrathPath=C:\Games\Pathfinder Wrath of the Righteous - Enhanced Edition
    exit /b 1
)

powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0build.ps1" %*
exit /b %ERRORLEVEL%
