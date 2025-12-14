# Инструкция по установке

## Быстрая установка

```bash
cd selenium_tests
pip install -r requirements.txt
```

## Пошаговая установка

### 1. Проверьте Python

Убедитесь, что Python установлен:

```bash
python --version
# Должно быть: Python 3.8 или выше
```

### 2. Установите зависимости

```bash
pip install selenium==4.15.2
pip install pytest==7.4.3
pip install pytest-html==4.1.1
pip install webdriver-manager==4.0.1
```

Или используйте файл requirements.txt:

```bash
pip install -r requirements.txt
```

### 3. Установите Google Chrome

Убедитесь, что установлен Google Chrome браузер:
- Скачайте с https://www.google.com/chrome/
- Установите последнюю версию

ChromeDriver будет установлен автоматически при первом запуске тестов через `webdriver-manager`.

### 4. Проверьте установку

```bash
python -c "import selenium; print('Selenium OK')"
python -c "import pytest; print('pytest OK')"
python -c "from webdriver_manager.chrome import ChromeDriverManager; print('webdriver-manager OK')"
```

## Проблемы при установке

### Ошибка: "Could not find a version that satisfies the requirement"

**Решение**:
1. Обновите pip: `python -m pip install --upgrade pip`
2. Попробуйте установить без указания версий: `pip install selenium pytest pytest-html webdriver-manager`

### Ошибка: "ModuleNotFoundError: No module named 'webdriver_manager'"

**Решение**:
```bash
pip install webdriver-manager
```

### Ошибка: "ChromeDriver not found"

**Решение**:
1. Убедитесь, что установлен Google Chrome
2. При первом запуске тестов `webdriver-manager` автоматически скачает нужную версию ChromeDriver
3. Нужен доступ к интернету для первоначальной загрузки

### Ошибка: "Permission denied" при установке

**Решение Windows**:
```bash
python -m pip install --user -r requirements.txt
```

**Решение Linux/Mac**:
```bash
pip3 install --user -r requirements.txt
```

## Проверка готовности

После установки запустите простой тест:

```bash
pytest --collect-only
```

Если команда выполнилась без ошибок, установка прошла успешно!

