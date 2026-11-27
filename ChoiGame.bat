@echo off
rem Vao game ngay: chay ban build san o Build\Rejection.exe (chua co thi build truoc).
cd /d "%~dp0"
if not exist "Build\Rejection.exe" call "%~dp0BuildGame.bat" nopause
if not exist "Build\Rejection.exe" (
  echo Chua co ban build. Xem loi o tren.
  pause
  exit /b 1
)
start "" "Build\Rejection.exe"
