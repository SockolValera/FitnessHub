"""
Скрипт для исправления проблем с ChromeDriver
Очищает кеш webdriver-manager и переустанавливает ChromeDriver
"""
import os
import shutil
import sys

def clear_webdriver_cache():
    """Очистить кеш webdriver-manager"""
    cache_paths = [
        os.path.join(os.path.expanduser('~'), '.wdm'),
        os.path.join(os.path.expanduser('~'), '.cache', 'selenium'),
    ]
    
    print("Очистка кеша webdriver-manager...")
    for cache_path in cache_paths:
        if os.path.exists(cache_path):
            try:
                shutil.rmtree(cache_path, ignore_errors=True)
                print(f"  ✓ Удалено: {cache_path}")
            except Exception as e:
                print(f"  ✗ Ошибка при удалении {cache_path}: {e}")
        else:
            print(f"  - Не найдено: {cache_path}")
    
    print("\nКеш очищен!")

def reinstall_chromedriver():
    """Переустановить ChromeDriver"""
    try:
        from webdriver_manager.chrome import ChromeDriverManager
        print("\nПереустановка ChromeDriver...")
        driver_path = ChromeDriverManager().install()
        print(f"✓ ChromeDriver установлен: {driver_path}")
        
        # Проверяем, что файл существует и доступен
        if os.path.exists(driver_path):
            print(f"✓ Файл существует: {driver_path}")
            print(f"✓ Размер файла: {os.path.getsize(driver_path)} байт")
        else:
            print(f"✗ Файл не найден: {driver_path}")
            
    except Exception as e:
        print(f"✗ Ошибка при установке ChromeDriver: {e}")
        print("\nПопробуйте:")
        print("1. Убедитесь, что установлен Google Chrome")
        print("2. Проверьте подключение к интернету")
        print("3. Скачайте ChromeDriver вручную с https://chromedriver.chromium.org/")

if __name__ == "__main__":
    print("=" * 60)
    print("Исправление проблем с ChromeDriver")
    print("=" * 60)
    
    clear_webdriver_cache()
    reinstall_chromedriver()
    
    print("\n" + "=" * 60)
    print("Готово! Теперь попробуйте запустить тесты:")
    print("pytest -v")
    print("=" * 60)

