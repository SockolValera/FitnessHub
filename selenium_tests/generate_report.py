"""
Генерация подробного отчёта по тестированию
"""
import os
import json
import subprocess
import sys
from datetime import datetime


def run_tests_and_generate_report():
    """Запустить тесты и сгенерировать отчёт"""
    print("=" * 70)
    print("Запуск тестов и генерация отчёта")
    print("=" * 70)
    
    timestamp = datetime.now().strftime("%Y%m%d_%H%M%S")
    report_dir = f"reports_{timestamp}"
    os.makedirs(report_dir, exist_ok=True)
    
    # Запуск тестов с JSON отчётом
    print("\n1. Запуск тестов...")
    json_report = os.path.join(report_dir, "test_results.json")
    html_report = os.path.join(report_dir, "test_report.html")
    
    cmd = [
        sys.executable, "-m", "pytest",
        "test_selected.py",
        "-v",
        f"--json-report --json-report-file={json_report}",
        f"--html={html_report}",
        "--self-contained-html",
        "--tb=short"
    ]
    
    # Для JSON отчёта нужен pytest-json-report
    try:
        result = subprocess.run(
            ["pytest", "test_selected.py", "-v", 
             f"--html={html_report}", "--self-contained-html", "--tb=short"],
            capture_output=True,
            text=True
        )
        print(result.stdout)
        
        # Генерируем текстовый отчёт
        generate_text_report(result.stdout, report_dir, timestamp)
        
        # Генерируем детальный отчёт
        generate_detailed_report(result.stdout, result.returncode, report_dir, timestamp)
        
        print(f"\n✓ Отчёты сохранены в папку: {report_dir}/")
        print(f"  - HTML отчёт: {html_report}")
        print(f"  - Текстовый отчёт: {os.path.join(report_dir, 'test_report.txt')}")
        print(f"  - Детальный отчёт: {os.path.join(report_dir, 'TESTING_REPORT.md')}")
        
    except Exception as e:
        print(f"Ошибка при запуске тестов: {e}")


def parse_test_output(output):
    """Парсинг вывода pytest"""
    tests = {
        'passed': [],
        'failed': [],
        'skipped': [],
        'errors': []
    }
    
    lines = output.split('\n')
    current_test = None
    
    for line in lines:
        if '::' in line and ('PASSED' in line or 'FAILED' in line or 'SKIPPED' in line or 'ERROR' in line):
            parts = line.split('::')
            if len(parts) >= 2:
                test_name = parts[-1].strip()
                if 'PASSED' in line:
                    tests['passed'].append(test_name)
                elif 'FAILED' in line:
                    tests['failed'].append(test_name)
                elif 'SKIPPED' in line:
                    tests['skipped'].append(test_name)
                elif 'ERROR' in line:
                    tests['errors'].append(test_name)
        
        # Собираем статистику
        if 'passed' in line.lower() and 'failed' in line.lower():
            # Парсим строку типа "10 passed, 2 failed, 3 skipped"
            pass
    
    return tests


def generate_text_report(output, report_dir, timestamp):
    """Генерация текстового отчёта"""
    report_file = os.path.join(report_dir, "test_report.txt")
    
    with open(report_file, 'w', encoding='utf-8') as f:
        f.write("=" * 70 + "\n")
        f.write("ОТЧЁТ ПО АВТОМАТИЗИРОВАННОМУ ТЕСТИРОВАНИЮ\n")
        f.write("=" * 70 + "\n\n")
        f.write(f"Дата и время: {datetime.now().strftime('%Y-%m-%d %H:%M:%S')}\n")
        f.write(f"Файл тестов: test_selected.py\n")
        f.write(f"Количество тестов: 10\n\n")
        f.write("-" * 70 + "\n")
        f.write("РЕЗУЛЬТАТЫ ТЕСТИРОВАНИЯ\n")
        f.write("-" * 70 + "\n\n")
        f.write(output)
    
    print(f"✓ Текстовый отчёт сохранён: {report_file}")


def generate_detailed_report(output, exit_code, report_dir, timestamp):
    """Генерация детального отчёта в Markdown"""
    report_file = os.path.join(report_dir, "TESTING_REPORT.md")
    
    tests = parse_test_output(output)
    total = len(tests['passed']) + len(tests['failed']) + len(tests['skipped']) + len(tests['errors'])
    
    with open(report_file, 'w', encoding='utf-8') as f:
        f.write("# Отчёт по автоматизированному тестированию\n\n")
        f.write(f"**Дата и время:** {datetime.now().strftime('%Y-%m-%d %H:%M:%S')}\n\n")
        f.write(f"**Файл тестов:** `test_selected.py`\n\n")
        f.write("---\n\n")
        
        # Статистика
        f.write("## 📊 Статистика\n\n")
        f.write("| Категория | Количество | Процент |\n")
        f.write("|-----------|------------|----------|\n")
        
        if total > 0:
            f.write(f"| ✅ Пройдено | {len(tests['passed'])} | {len(tests['passed'])/total*100:.1f}% |\n")
            f.write(f"| ❌ Упало | {len(tests['failed'])} | {len(tests['failed'])/total*100:.1f}% |\n")
            f.write(f"| ⏭️ Пропущено | {len(tests['skipped'])} | {len(tests['skipped'])/total*100:.1f}% |\n")
            f.write(f"| ⚠️ Ошибки | {len(tests['errors'])} | {len(tests['errors'])/total*100:.1f}% |\n")
            f.write(f"| **Всего** | **{total}** | **100%** |\n\n")
        else:
            f.write("| ⚠️ Тесты не запущены | - | - |\n\n")
        
        # Детали по тестам
        f.write("## 📋 Детали тестов\n\n")
        
        if tests['passed']:
            f.write("### ✅ Успешно пройденные тесты\n\n")
            for i, test in enumerate(tests['passed'], 1):
                f.write(f"{i}. `{test}`\n")
            f.write("\n")
        
        if tests['failed']:
            f.write("### ❌ Упавшие тесты\n\n")
            for i, test in enumerate(tests['failed'], 1):
                f.write(f"{i}. `{test}`\n")
            f.write("\n")
            f.write("> **Примечание:** Для негативных тестов это может быть ожидаемо (они находят баги)\n\n")
        
        if tests['skipped']:
            f.write("### ⏭️ Пропущенные тесты\n\n")
            for i, test in enumerate(tests['skipped'], 1):
                f.write(f"{i}. `{test}`\n")
            f.write("\n")
        
        if tests['errors']:
            f.write("### ⚠️ Тесты с ошибками\n\n")
            for i, test in enumerate(tests['errors'], 1):
                f.write(f"{i}. `{test}`\n")
            f.write("\n")
        
        # Выводы
        f.write("## 📝 Выводы\n\n")
        
        if len(tests['failed']) > 0:
            f.write(f"- Обнаружено проблем: **{len(tests['failed'])}**\n")
            f.write("- Рекомендуется проверить найденные баги\n")
        
        if len(tests['passed']) >= 7:
            f.write("- Большинство позитивных тестов прошли успешно ✅\n")
        
        if len(tests['errors']) > 0:
            f.write(f"- Обнаружено ошибок выполнения: **{len(tests['errors'])}**\n")
            f.write("- Проверьте, что приложение запущено и доступно\n")
        
        f.write("\n---\n\n")
        f.write(f"*Отчёт сгенерирован автоматически {datetime.now().strftime('%Y-%m-%d %H:%M:%S')}*\n")
    
    print(f"✓ Детальный отчёт сохранён: {report_file}")


if __name__ == "__main__":
    run_tests_and_generate_report()

