@echo off
call npm run build
call copy-to-release.bat
pause