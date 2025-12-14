"""
Скрипт для запуска Selenium тестов
"""
import subprocess
import sys
import os

def main():
    """Запуск тестов"""
    # Устанавливаем зависимости если нужно
    print("Проверка зависимостей...")
    try:
        import selenium
        import pytest
    except ImportError:
        print("Установка зависимостей...")
        subprocess.check_call([sys.executable, "-m", "pip", "install", "-r", "requirements.txt"])
    
    # Запускаем тесты
    print("\nЗапуск Selenium тестов...\n")
    os.chdir(os.path.dirname(os.path.abspath(__file__)))
    
    cmd = [
        sys.executable, "-m", "pytest",
        "-v",
        "--html=report.html",
        "--self-contained-html",
        "--tb=short"
    ]
    
    result = subprocess.run(cmd)
    return result.returncode

if __name__ == "__main__":
    sys.exit(main())

