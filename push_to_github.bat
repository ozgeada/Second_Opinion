@echo off
REM Second Opinion - uploads this Unity project to a GitHub repository.
REM Run it by double-clicking. Needs Git for Windows: https://git-scm.com/download/win
cd /d "%~dp0"

where git >nul 2>nul
if errorlevel 1 (
  echo Git bulunamadi. Once Git for Windows kurun: https://git-scm.com/download/win
  pause
  exit /b 1
)

REM Git needs a name and e-mail for the commit (saved only for this project).
git config user.name >nul 2>nul
if errorlevel 1 (
  if not exist .git git init -b main
  set /p GNAME=Adiniz soyadiniz:
  set /p GMAIL=GitHub e-posta adresiniz:
)
if defined GNAME git config user.name "%GNAME%"
if defined GMAIL git config user.email "%GMAIL%"

if not exist .git git init -b main

echo.
echo GitHub'da BOS bir repo acin (README eklemeden) ve adresini buraya yapistirin.
set /p REPO=Repo adresi (orn. https://github.com/kullanici/second-opinion.git):
if "%REPO%"=="" (
  echo Adres girilmedi.
  pause
  exit /b 1
)

git add -A
git commit -m "Second Opinion: playable Day 0-2 (Unity 6000.3.12f1)"
git branch -M main
git remote remove origin >nul 2>nul
git remote add origin %REPO%
git push -u origin main

echo.
if errorlevel 1 (
  echo Yukleme basarisiz oldu. Yukaridaki hata mesajini kontrol edin.
) else (
  echo Tamam! Proje GitHub'a yuklendi: %REPO%
)
pause
