@echo off
echo Збірка проєкту...
dotnet build "ExpenseManager.UI" -f net8.0-windows10.0.19041.0 -c Debug --verbosity quiet
if %errorlevel% neq 0 (
    echo Помилка збірки!
    pause
    exit /b 1
)
echo Запуск...
start "" "ExpenseManager.UI\bin\Debug\net8.0-windows10.0.19041.0\win10-x64\ExpenseManager.UI.exe"
