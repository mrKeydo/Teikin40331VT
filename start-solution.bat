@echo off
echo Запуск решения Teikin40331Labs...
echo.
echo Выберите вариант запуска:
echo 1. UI + Api (профиль 1)
echo 2. Api + Blasor (профиль 2)
echo 3. Только Api
echo 4. Только UI
echo 5. Только Blasor
echo.
set /p choice="Введите номер (1-5): "

if "%choice%"=="1" (
    echo Запуск UI и Api...
    start "Teikin40331Labs.Api" cmd /k "cd Teikin40331Labs.Api && dotnet run"
    timeout /t 3 /nobreak >nul
    start "Teikin40331Labs.UI" cmd /k "cd Teikin40331Labs.UI && dotnet run"
    echo Оба проекта запущены в отдельных окнах
) else if "%choice%"=="2" (
    echo Запуск Api и Blasor...
    start "Teikin40331Labs.Api" cmd /k "cd Teikin40331Labs.Api && dotnet run"
    timeout /t 3 /nobreak >nul
    start "Teikin40331Labs.Blasor" cmd /k "cd Teikin40331Labs.Blasor && dotnet run"
    echo Оба проекта запущены в отдельных окнах
) else if "%choice%"=="3" (
    echo Запуск Api...
    cd Teikin40331Labs.Api
    dotnet run
) else if "%choice%"=="4" (
    echo Запуск UI...
    cd Teikin40331Labs.UI
    dotnet run
) else if "%choice%"=="5" (
    echo Запуск Blasor...
    cd Teikin40331Labs.Blasor
    dotnet run
) else (
    echo Неверный выбор!
    pause
    exit /b 1
)

pause
