# Быстрый старт - Selenium тестирование

## Шаг 1: Установка зависимостей

**ВАЖНО**: Убедитесь, что вы в папке `selenium_tests`:

```bash
cd selenium_tests
```

Затем установите зависимости:

```bash
pip install -r requirements.txt
```

**Если возникли ошибки**, попробуйте:
```bash
# Обновить pip
python -m pip install --upgrade pip

# Установить по одной
pip install selenium
pip install pytest
pip install pytest-html
pip install webdriver-manager
```

Подробнее см. `INSTALL.md`

## Шаг 2: Запуск приложения

Откройте новый терминал и запустите приложение:

```bash
cd newProject
.\run.bat
```

Или вручную:

```bash
cd newProject\src\FitnessHubAPI
dotnet run
```

Приложение должно запуститься на `http://localhost:5000` (основной порт).

## Шаг 3: Запуск тестов

В терминале из папки `selenium_tests`:

```bash
# Все тесты
pytest -v

# С HTML отчетом
pytest -v --html=report.html --self-contained-html

# Используя скрипт
python run_tests.py
```

## Шаг 4: Просмотр результатов

1. Результаты в консоли
2. HTML отчет: откройте `report.html` в браузере
3. Скриншоты при ошибках: папка `screenshots/`

## Быстрые команды

```bash
# Конкретный файл тестов
pytest test_clients.py -v

# Конкретный тест
pytest test_clients.py::TestClients::test_create_client_positive -v

# Только позитивные тесты
pytest -v -m positive

# Только тесты на баги
pytest test_bugs.py -v
```

## Настройка (опционально)

Отредактируйте `config.py` если нужно:
- Изменить URL приложения
- Включить headless режим (без окна браузера)

## Проблемы?

1. **ChromeDriver не найден**: Убедитесь, что установлен Google Chrome
2. **Не может подключиться**: Проверьте, что приложение запущено
3. **Тесты падают**: Проверьте скриншоты в папке `screenshots/`

Подробная документация: `README.md` и `SELENIUM_TESTING_DOCUMENTATION.md`

