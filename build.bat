@echo off
chcp 65001 >nul
dotnet publish CWChess.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o dist
if exist assets\i.html copy /Y assets\i.html dist\ >nul
if exist assets\index.html copy /Y assets\index.html dist\ >nul
if exist i.html copy /Y i.html dist\ >nul
if exist index.html copy /Y index.html dist\ >nul
echo.
echo Готово! Ищите CWChess.exe в папке dist
pause
