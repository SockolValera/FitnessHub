# Решение проблем с ChromeDriver

## Ошибка: [WinError 193] %1 не является приложением Win32

Эта ошибка означает, что ChromeDriver был скачан неправильно или поврежден.

### Решение 1: Очистка кеша и переустановка (Автоматически)

Запустите скрипт для автоматического исправления:

```bash
python fix_chromedriver.py
```

### Решение 2: Очистка кеша вручную

1. Закройте все окна браузера и терминалы с тестами

2. Удалите кеш webdriver-manager:
   - Windows: `C:\Users\<ваш_пользователь>\.wdm`
   - Или выполните в Python:
   ```python
   import shutil, os
   cache_path = os.path.join(os.path.expanduser('~'), '.wdm')
   shutil.rmtree(cache_path, ignore_errors=True)
   print('Кеш очищен!')
   ```

3. Запустите тесты снова

### Решение 3: Проверка версии Chrome

Убедитесь, что установлен последний Chrome:

1. Откройте Chrome
2. Меню (три точки) → Справка → О браузере Google Chrome
3. Запишите версию (например, 131.0.6778.85)

### Решение 4: Ручная установка ChromeDriver

1. Узнайте версию Chrome (см. выше)

2. Скачайте соответствующий ChromeDriver:
   - https://chromedriver.chromium.org/downloads
   - Или https://googlechromelabs.github.io/chrome-for-testing/

3. Распакуйте `chromedriver.exe` в папку, которая в PATH:
   - Например: `C:\Windows\System32\`
   - Или создайте папку `C:\chromedriver\` и добавьте в PATH

4. Проверьте установку:
   ```bash
   chromedriver --version
   ```

5. Обновите `base_test.py`, чтобы использовать ChromeDriver из PATH:
   ```python
   service = Service()  # Без параметров - использует из PATH
   ```

### Решение 5: Использование Chrome for Testing

Chrome for Testing - это специальная версия Chrome для автоматизации:

1. Скачайте Chrome for Testing: https://googlechromelabs.github.io/chrome-for-testing/
2. Скачайте соответствующий ChromeDriver
3. Укажите путь к Chrome в коде:

```python
chrome_options.binary_location = r"C:\path\to\chrome-for-testing\chrome.exe"
```

## Проверка установки

После исправления проверьте:

```bash
# Проверка Python пакетов
python -c "from selenium import webdriver; print('Selenium OK')"
python -c "from webdriver_manager.chrome import ChromeDriverManager; print('webdriver-manager OK')"

# Проверка ChromeDriver (если установлен вручную)
chromedriver --version
```

## Альтернативные решения

### Использование Firefox (GeckoDriver)

Если проблемы с Chrome сохраняются, можно использовать Firefox:

1. Установите Firefox
2. Установите `geckodriver`:
   ```bash
   pip install webdriver-manager
   ```

3. Измените `base_test.py`:
   ```python
   from selenium.webdriver.firefox.service import Service
   from webdriver_manager.firefox import GeckoDriverManager
   
   service = Service(GeckoDriverManager().install())
   self.driver = webdriver.Firefox(service=service, options=firefox_options)
   ```

## Дополнительные команды

### Полная переустановка зависимостей

```bash
pip uninstall selenium webdriver-manager -y
pip install selenium==4.15.2 webdriver-manager==4.0.1
python fix_chromedriver.py
```

### Проверка пути к Chrome

```python
import os
chrome_paths = [
    r"C:\Program Files\Google\Chrome\Application\chrome.exe",
    r"C:\Program Files (x86)\Google\Chrome\Application\chrome.exe",
]
for path in chrome_paths:
    if os.path.exists(path):
        print(f"Chrome найден: {path}")
```

## Контакты для помощи

Если проблема не решена:
1. Проверьте версию Python (должна быть 3.8+)
2. Проверьте, что используете 64-битную версию Python
3. Проверьте логи в консоли на наличие дополнительных ошибок

