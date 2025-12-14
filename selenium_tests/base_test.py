"""
Базовый класс для всех Selenium тестов
"""
import os
import time
import pytest
from selenium import webdriver
from selenium.webdriver.chrome.service import Service
from selenium.webdriver.chrome.options import Options
from selenium.webdriver.support.ui import WebDriverWait
from selenium.webdriver.support import expected_conditions as EC
from selenium.common.exceptions import TimeoutException, WebDriverException

try:
    from webdriver_manager.chrome import ChromeDriverManager
    WEBDRIVER_MANAGER_AVAILABLE = True
except ImportError:
    WEBDRIVER_MANAGER_AVAILABLE = False
    print("ВНИМАНИЕ: webdriver-manager не установлен. Установите: pip install webdriver-manager")

import config


class BaseTest:
    """Базовый класс для всех тестов"""
    
    @pytest.fixture(autouse=True)
    def setup(self, request):
        """Инициализация драйвера перед каждым тестом"""
        # Настройка Chrome опций
        chrome_options = Options()
        if config.HEADLESS:
            chrome_options.add_argument("--headless")
            chrome_options.add_argument("--headless=new")  # Новый headless режим Chrome
        chrome_options.add_argument("--no-sandbox")
        chrome_options.add_argument("--disable-dev-shm-usage")
        chrome_options.add_argument("--disable-gpu")
        chrome_options.add_argument("--window-size=1920,1080")
        chrome_options.add_argument("--ignore-certificate-errors")
        chrome_options.add_argument("--ignore-ssl-errors")
        chrome_options.add_argument("--disable-blink-features=AutomationControlled")
        chrome_options.add_argument("--disable-logging")
        chrome_options.add_argument("--log-level=3")  # Только критические ошибки
        chrome_options.add_experimental_option('excludeSwitches', ['enable-logging', 'enable-automation'])
        chrome_options.add_experimental_option('useAutomationExtension', False)
        # Отключаем ненужные сервисы Chrome
        chrome_options.add_experimental_option('prefs', {
            'profile.default_content_setting_values.notifications': 2,
            'profile.default_content_settings.popups': 0,
            'profile.managed_default_content_settings.images': 2
        })
        
        # Инициализация драйвера
        try:
            # Сначала проверяем, указан ли путь к ChromeDriver в конфиге
            if config.CHROMEDRIVER_PATH and os.path.exists(config.CHROMEDRIVER_PATH):
                print(f"Используется ChromeDriver из конфига: {config.CHROMEDRIVER_PATH}")
                service = Service(config.CHROMEDRIVER_PATH)
            elif WEBDRIVER_MANAGER_AVAILABLE:
                try:
                    # Используем webdriver-manager для автоматической установки
                    driver_manager = ChromeDriverManager()
                    driver_path = driver_manager.install()
                    print(f"ChromeDriver установлен через webdriver-manager: {driver_path}")
                    service = Service(driver_path)
                except Exception as wdm_error:
                    print(f"Ошибка webdriver-manager: {wdm_error}")
                    print("Пытаемся использовать ChromeDriver из PATH...")
                    # Пытаемся использовать ChromeDriver из PATH
                    service = Service()
            else:
                # Пытаемся использовать ChromeDriver из PATH
                service = Service()
            
            self.driver = webdriver.Chrome(service=service, options=chrome_options)
            self.driver.implicitly_wait(config.IMPLICIT_WAIT)
            self.driver.set_page_load_timeout(config.PAGE_LOAD_TIMEOUT)
            self.wait = WebDriverWait(self.driver, config.IMPLICIT_WAIT)
        except Exception as e:
            error_msg = f"Не удалось инициализировать Chrome драйвер: {e}\n\n"
            error_msg += "РЕШЕНИЕ:\n"
            error_msg += "1. Убедитесь, что установлен Google Chrome (последняя версия)\n"
            error_msg += "2. Очистите кеш webdriver-manager:\n"
            error_msg += "   - Удалите папку: C:\\Users\\<ваш_пользователь>\\.wdm\n"
            error_msg += "   - Или выполните: python -c \"from webdriver_manager.chrome import ChromeDriverManager; import shutil; import os; cache_path = os.path.join(os.path.expanduser('~'), '.wdm'); shutil.rmtree(cache_path, ignore_errors=True); print('Кеш очищен')\"\n"
            error_msg += "3. Попробуйте запустить тесты снова\n"
            error_msg += "4. Если проблема сохраняется, скачайте ChromeDriver вручную с https://chromedriver.chromium.org/"
            pytest.skip(error_msg)
        
        # Определяем базовый URL (пробуем HTTPS, если не работает - HTTP)
        self.base_url = self._get_base_url()
        
        yield
        
        # Cleanup после теста
        if hasattr(self, 'driver') and self.driver:
            try:
                # Проверяем, был ли тест провален (если доступно)
                test_failed = False
                if hasattr(request.node, 'rep_call') and hasattr(request.node.rep_call, 'failed'):
                    test_failed = request.node.rep_call.failed
                elif hasattr(request.node, 'rep_setup') and hasattr(request.node.rep_setup, 'failed'):
                    test_failed = request.node.rep_setup.failed
                
                if config.SCREENSHOT_ON_FAILURE and test_failed:
                    self._take_screenshot(request.node.name)
            except:
                pass  # Игнорируем ошибки при проверке статуса теста
            
            try:
                # Полностью закрываем браузер и все процессы
                self.driver.quit()
                # Даём время на закрытие
                import time
                time.sleep(0.5)
            except Exception as e:
                # Если quit() не сработал, пробуем close()
                try:
                    self.driver.close()
                except:
                    pass
    
    def _get_base_url(self):
        """Получить рабочий базовый URL"""
        # Сначала пробуем HTTP (основной порт 5000)
        try:
            self.driver.get(config.BASE_URL)
            time.sleep(2)
            # Проверяем, что мы на правильной странице (не страница ошибки)
            if "error" not in self.driver.current_url.lower():
                return config.BASE_URL
        except Exception as e:
            print(f"HTTP (порт 5000) не доступен: {e}")
        
        # Если HTTP не работает, пробуем HTTPS
        try:
            self.driver.get(config.BASE_URL_HTTPS)
            time.sleep(2)
            if "error" not in self.driver.current_url.lower():
                return config.BASE_URL_HTTPS
        except Exception as e:
            print(f"HTTPS (порт 5001) также не доступен: {e}")
        
        # Если ничего не сработало
        pytest.skip("Не удалось подключиться к приложению. Убедитесь, что приложение запущено на порту 5000.")
        return None  # Этот код никогда не выполнится, но для явности
    
    def _take_screenshot(self, test_name):
        """Сделать скриншот при ошибке"""
        if not os.path.exists(config.SCREENSHOT_DIR):
            os.makedirs(config.SCREENSHOT_DIR)
        screenshot_path = os.path.join(config.SCREENSHOT_DIR, f"{test_name}.png")
        try:
            self.driver.save_screenshot(screenshot_path)
            print(f"Скриншот сохранен: {screenshot_path}")
        except Exception as e:
            print(f"Не удалось сохранить скриншот: {e}")
    
    def navigate_to(self, path):
        """Перейти на указанную страницу"""
        url = f"{self.base_url}{path}"
        self.driver.get(url)
        time.sleep(config.ACTION_DELAY)
    
    def click_element(self, by, value, timeout=None):
        """Кликнуть на элемент с ожиданием"""
        wait = self.wait if timeout is None else WebDriverWait(self.driver, timeout)
        element = wait.until(EC.element_to_be_clickable((by, value)))
        element.click()
        time.sleep(config.ACTION_DELAY)
    
    def send_keys(self, by, value, text):
        """Ввести текст в элемент"""
        element = self.wait.until(EC.presence_of_element_located((by, value)))
        element.clear()
        element.send_keys(text)
        time.sleep(config.ACTION_DELAY / 2)
    
    def get_text(self, by, value):
        """Получить текст элемента"""
        element = self.wait.until(EC.presence_of_element_located((by, value)))
        return element.text
    
    def is_element_present(self, by, value, timeout=5):
        """Проверить наличие элемента"""
        try:
            WebDriverWait(self.driver, timeout).until(
                EC.presence_of_element_located((by, value))
            )
            return True
        except TimeoutException:
            return False
    
    def wait_for_url_contains(self, text, timeout=10):
        """Ожидать, что URL содержит указанный текст"""
        try:
            WebDriverWait(self.driver, timeout).until(
                lambda driver: text in driver.current_url
            )
            return True
        except TimeoutException:
            return False


@pytest.hookimpl(hookwrapper=True, tryfirst=True)
def pytest_runtest_makereport(item, call):
    """Хук для получения результатов теста"""
    outcome = yield
    rep = outcome.get_result()
    # Сохраняем результат для использования в teardown
    setattr(item, f"rep_{rep.when}", rep)
    return rep

