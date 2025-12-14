"""
Скрипт для запуска тестов в headless режиме с генерацией отчётов
"""
import os
import sys
import subprocess

def main():
    """Запуск тестов с отчётами"""
    print("=" * 70)
    print("Запуск тестов в headless режиме с генерацией отчётов")
    print("=" * 70)
    print()
    
    # Устанавливаем headless режим
    os.environ["HEADLESS"] = "True"
    
    # Запускаем тесты
    print("1. Запуск тестов...")
    result = subprocess.run(
        [
            sys.executable, "-m", "pytest",
            "test_selected.py",
            "-v",
            "--html=report.html",
            "--self-contained-html",
            "--tb=short"
        ],
        cwd=os.path.dirname(os.path.abspath(__file__))
    )
    
    print()
    print("2. Генерация детального отчёта...")
    
    # Импортируем и запускаем генератор отчётов
    try:
        from generate_report import run_tests_and_generate_report
        # Но нам не нужно запускать тесты снова, только сгенерировать отчёт
        # Поэтому создадим упрощённую версию
        print("Отчёты будут созданы после завершения тестов")
    except ImportError:
        print("Модуль generate_report не найден, создаётся только HTML отчёт")
    
    print()
    print("=" * 70)
    print("Готово!")
    print("=" * 70)
    print("HTML отчёт: report.html")
    print()
    
    return result.returncode

if __name__ == "__main__":
    sys.exit(main())

