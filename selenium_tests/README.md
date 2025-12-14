# Selenium Тестирование Fitness Hub API

Этот каталог содержит автоматизированные тесты для веб-приложения Fitness Hub API, написанные с использованием Selenium WebDriver и Python.

## Содержание

- [Установка](#установка)
- [Конфигурация](#конфигурация)
- [Запуск тестов](#запуск-тестов)
- [Структура тестов](#структура-тестов)
- [Типы тестов](#типы-тестов)
- [Найденные баги](#найденные-баги)
- [Документация](#документация)

## Установка

### Требования

- Python 3.8 или выше
- Google Chrome браузер
- .NET 8.0 SDK (для запуска приложения)
- ChromeDriver (устанавливается автоматически через webdriver-manager)

### Установка зависимостей

```bash
pip install -r requirements.txt
```

Или используйте скрипт:

```bash
python run_tests.py
```

## Конфигурация

Все настройки находятся в файле `config.py`:

- **BASE_URL**: Базовый URL приложения (по умолчанию `http://localhost:5000`)
- **BASE_URL_HTTPS**: Альтернативный URL для HTTPS (по умолчанию `https://localhost:5001`)
- **HEADLESS**: Запуск браузера в headless режиме (по умолчанию `False`)
- **IMPLICIT_WAIT**: Неявное ожидание элементов (по умолчанию 10 секунд)
- **PAGE_LOAD_TIMEOUT**: Таймаут загрузки страницы (по умолчанию 30 секунд)

### Переменные окружения

Вы можете переопределить настройки через переменные окружения:

```bash
# Windows
set BASE_URL=http://localhost:5000
set HEADLESS=True

# Linux/Mac
export BASE_URL=http://localhost:5000
export HEADLESS=True
```

## Запуск тестов

### Перед запуском тестов

Убедитесь, что приложение запущено:

```bash
cd ../src/FitnessHubAPI
dotnet run
```

Или используйте скрипт:

```bash
cd ..
.\run.bat
```

### Запуск всех тестов

```bash
pytest -v
```

### Запуск с HTML отчетом

```bash
pytest -v --html=report.html --self-contained-html
```

**Примечание**: Для генерации HTML отчетов нужен пакет `pytest-html`, который уже включен в `requirements.txt`.

### Запуск конкретного файла тестов

```bash
pytest test_clients.py -v
```

### Запуск конкретного теста

```bash
pytest test_clients.py::TestClients::test_create_client_positive -v
```

### Запуск только позитивных тестов

```bash
pytest -v -m positive
```

### Запуск только негативных тестов

```bash
pytest -v -m negative
```

### Запуск тестов на поиск багов

```bash
pytest test_bugs.py -v
```

### Использование скриптов

**Windows:**
```bash
run_tests.bat
```

**Кроссплатформенный Python скрипт:**
```bash
python run_tests.py
```

## Структура тестов

```
selenium_tests/
├── config.py                 # Конфигурация тестов
├── base_test.py              # Базовый класс для всех тестов
├── test_dashboard.py         # Тесты главной страницы
├── test_clients.py           # Тесты страницы клиентов
├── test_instructors.py       # Тесты страницы инструкторов
├── test_sessions.py          # Тесты страницы сессий
├── test_gear.py              # Тесты страницы оборудования
├── test_navigation.py        # Тесты навигации
├── test_bugs.py              # Тесты для поиска багов
├── requirements.txt          # Python зависимости
├── pytest.ini               # Конфигурация pytest
├── README.md                # Эта документация
├── BUGS_FOUND.md            # Документация найденных багов
└── screenshots/             # Скриншоты при ошибках (создается автоматически)
```

## Типы тестов

### Позитивные тесты

Проверяют корректную работу функциональности при валидных данных:

- Загрузка страниц
- Создание записей с валидными данными
- Навигация между страницами
- Отображение списков
- Работа кнопок

**Примеры:**
- `test_clients_page_loads()` - проверка загрузки страницы клиентов
- `test_create_client_positive()` - создание клиента с валидными данными
- `test_dashboard_navigation_links()` - проверка навигационных ссылок

### Негативные тесты

Проверяют обработку ошибок и валидацию при невалидных данных:

- Создание записей с пустыми полями
- Создание записей с невалидными данными
- Валидация полей форм
- Проверка граничных значений

**Примеры:**
- `test_create_client_negative_empty_fields()` - попытка создать клиента без данных
- `test_create_client_negative_invalid_email()` - создание с невалидным email
- `test_create_session_negative_invalid_duration()` - создание сессии с невалидной длительностью

### Тесты для поиска багов

Специальные тесты для выявления проблем в приложении:

- Проверка загрузки JavaScript функций
- Проверка безопасности форм
- Проверка обработки ошибок
- Проверка структуры HTML

**Примеры:**
- `test_bug_confirmDelete_function_loaded()` - проверка загрузки JS функции
- `test_bug_form_antiforgery_token()` - проверка Anti-Forgery токенов
- `test_bug_error_messages_display()` - проверка отображения ошибок

## Найденные баги

Подробная информация о найденных багах находится в файле [BUGS_FOUND.md](BUGS_FOUND.md).

### Краткое резюме:

1. **Критичный**: Отключение Anti-Forgery токена в формах удаления (проблема безопасности)
2. **Средний**: Проблемы с загрузкой JavaScript функций
3. **Средний**: Недостаточная валидация на клиенте
4. **Низкий**: Проблемы с обработкой ошибок API
5. **Низкий**: Возможная проблема со структурой HTML

## Документация

### Базовый класс BaseTest

Все тесты наследуются от `BaseTest`, который предоставляет:

- Автоматическую инициализацию Chrome драйвера
- Методы для работы с элементами:
  - `navigate_to(path)` - переход на страницу
  - `click_element(by, value)` - клик по элементу
  - `send_keys(by, value, text)` - ввод текста
  - `get_text(by, value)` - получение текста
  - `is_element_present(by, value)` - проверка наличия элемента
  - `wait_for_url_contains(text)` - ожидание URL
- Автоматическое создание скриншотов при ошибках

### Пример использования

```python
from base_test import BaseTest
from selenium.webdriver.common.by import By

class TestMyFeature(BaseTest):
    def test_example(self):
        # Переход на страницу
        self.navigate_to("/Clients")
        
        # Клик по кнопке
        self.click_element(By.XPATH, "//a[@href='/Clients/Create']")
        
        # Ввод текста
        self.send_keys(By.ID, "Client_FirstName", "Test")
        
        # Проверка элемента
        assert self.is_element_present(By.ID, "Client_FirstName")
```

## Решение проблем

### ChromeDriver не найден

WebDriver Manager должен автоматически скачать нужную версию ChromeDriver. Если проблема сохраняется:

1. Убедитесь, что Chrome установлен
2. Проверьте подключение к интернету
3. Обновите webdriver-manager: `pip install --upgrade webdriver-manager`

### Тесты не могут подключиться к приложению

1. Убедитесь, что приложение запущено
2. Проверьте URL в `config.py`
3. Попробуйте использовать HTTP вместо HTTPS (измените BASE_URL)

### Тесты падают из-за таймаутов

Увеличьте значения `IMPLICIT_WAIT` и `PAGE_LOAD_TIMEOUT` в `config.py`.

### Скриншоты не создаются

Проверьте права на запись в папку `screenshots/`. Папка создается автоматически.

## Дополнительные ресурсы

- [Selenium Documentation](https://www.selenium.dev/documentation/)
- [Pytest Documentation](https://docs.pytest.org/)
- [ChromeDriver Downloads](https://chromedriver.chromium.org/)

## Авторы

Тесты созданы для проекта Fitness Hub API в рамках курсовой работы.

## Лицензия

Этот проект создан в образовательных целях.

