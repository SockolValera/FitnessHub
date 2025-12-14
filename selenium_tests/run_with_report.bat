@echo off
REM Устанавливаем headless режим (без окна браузера)
set HEADLESS=True

echo ============================================
echo Запуск тестов...
echo ============================================

REM Запуск 10 тестов с HTML отчётом и сохранением вывода
pytest test_selected.py -v --html=report.html --self-contained-html --tb=line > pytest_output.txt 2>&1

echo.
echo Генерация детального отчёта...
python generate_detailed_report.py

echo.
echo ============================================
echo Готово!
echo ============================================
echo HTML отчёт: report.html
echo Детальный отчёт: DETAILED_TEST_REPORT.md
echo ============================================
pause

