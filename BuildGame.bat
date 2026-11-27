@echo off
rem Build lai game sau khi sua code: dung lai scene roi xuat Build\Rejection.exe.
rem Phai DONG Unity Editor truoc (batch mode khong chay duoc khi Editor dang mo project).
cd /d "%~dp0"
tasklist /fi "imagename eq Unity.exe" /v | find /i "Rejection" >nul && (
  echo Unity Editor dang mo project Rejection. Dong Editor roi chay lai.
  if not "%1"=="nopause" pause
  exit /b 1
)
echo [1/2] Dung lai scene...
call unity run "%~dp0." --no-banner -- -executeMethod Rejection.EditorTools.GameScenesBuilder.Build || goto fail
echo [2/2] Build Rejection.exe...
call unity build "%~dp0." --target StandaloneWindows64 -o "%~dp0Build\Rejection.exe" --no-tail --no-banner || goto fail
echo Xong. Chay ChoiGame.bat de vao game.
if not "%1"=="nopause" pause
exit /b 0
:fail
echo Build loi.
if not "%1"=="nopause" pause
exit /b 1
