@echo off
set HEADLESS=True
pytest test_selected.py -v --html=report.html --self-contained-html --tb=line
pause

