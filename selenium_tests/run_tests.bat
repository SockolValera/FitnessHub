@echo off
echo Установка зависимостей...
pip install -r requirements.txt

echo.
echo Запуск Selenium тестов...
pytest -v --html=report.html --self-contained-html

pause

