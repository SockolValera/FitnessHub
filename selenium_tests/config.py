"""
Конфигурация для Selenium тестов
"""
import os

# Базовый URL приложения
BASE_URL = os.getenv("BASE_URL", "http://localhost:5000")
# Альтернативный URL если нужно использовать HTTPS
BASE_URL_HTTPS = os.getenv("BASE_URL_HTTPS", "https://localhost:5001")

# Путь к ChromeDriver (если установлен вручную)
# Оставьте пустым, чтобы использовать webdriver-manager
CHROMEDRIVER_PATH = os.getenv("CHROMEDRIVER_PATH", r"F:\__Project\soft\chrome_driver\chromedriver-win64\chromedriver.exe")

# Настройки браузера
HEADLESS = os.getenv("HEADLESS", "True").lower() == "true"  # По умолчанию headless (без окна)
IMPLICIT_WAIT = 10  # секунды
PAGE_LOAD_TIMEOUT = 30  # секунды

# Скриншоты
SCREENSHOT_DIR = "screenshots"
SCREENSHOT_ON_FAILURE = True

# Время ожидания между действиями (для демонстрации)
ACTION_DELAY = 1  # секунды

