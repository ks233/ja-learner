@echo off
xcopy "%~dp0dist" "../JaLearner/bin/Release/net10.0-windows7.0/dist/" /E /I /Y /H /R
pause

