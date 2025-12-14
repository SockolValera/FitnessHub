@echo off
echo Запуск выбранных тестов (10 тестов: 7 позитивных + 3 негативных/баг-теста)
echo.
pytest test_selected.py -v --html=report_selected.html --self-contained-html
pause


