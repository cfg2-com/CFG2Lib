@echo off
setlocal

if "%~1"=="" goto :usage

set LIB=%~1
set PUSH=%~2
set TAG=
set VERSION_VAR=

call setRelease.bat

if /I "%LIB%"=="syslib" (
  set TAG=syslib-v%SYS_LIB_VER%
  set VERSION_VAR=SYS_LIB_VER
) else if /I "%LIB%"=="loglib" (
  set TAG=loglib-v%LOG_LIB_VER%
  set VERSION_VAR=LOG_LIB_VER
) else if /I "%LIB%"=="httplib" (
  set TAG=httplib-v%HTTP_LIB_VER%
  set VERSION_VAR=HTTP_LIB_VER
) else if /I "%LIB%"=="seclib" (
  set TAG=seclib-v%SEC_LIB_VER%
  set VERSION_VAR=SEC_LIB_VER
) else if /I "%LIB%"=="sqlitelib" (
  set TAG=sqlitelib-v%SQLITE_LIB_VER%
  set VERSION_VAR=SQLITE_LIB_VER
) else if /I "%LIB%"=="applib" (
  set TAG=applib-v%APP_LIB_VER%
  set VERSION_VAR=APP_LIB_VER
) else (
  echo Unknown library "%LIB%".
  goto :usage
)

git --no-pager rev-parse --verify "%TAG%" >nul 2>nul
if %ERRORLEVEL% EQU 0 (
  echo Tag "%TAG%" already exists locally.
  exit /b 1
)

git --no-pager tag -a "%TAG%" -m "Release %LIB% (%VERSION_VAR%)"
if %ERRORLEVEL% NEQ 0 (
  echo Failed to create tag "%TAG%".
  exit /b 1
)

echo Created tag "%TAG%".

if /I "%PUSH%"=="push" (
  git --no-pager push origin "%TAG%"
  if %ERRORLEVEL% NEQ 0 (
    echo Failed to push tag "%TAG%".
    exit /b 1
  )
  echo Pushed tag "%TAG%" to origin.
)

exit /b 0

:usage
echo Usage: tagRelease.bat ^<syslib^|loglib^|httplib^|seclib^|sqlitelib^|applib^> [push]
echo Example (local only): tagRelease.bat syslib
echo Example (create + push): tagRelease.bat syslib push
exit /b 1
