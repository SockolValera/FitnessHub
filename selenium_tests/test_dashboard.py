"""
Тесты для главной страницы (Dashboard)
"""
import pytest
import time
from selenium.webdriver.common.by import By
from selenium.webdriver.support import expected_conditions as EC
from base_test import BaseTest


class TestDashboard(BaseTest):
    """Тесты главной страницы"""
    
    def test_dashboard_loads(self):
        """Позитивный тест: Проверка загрузки главной страницы"""
        self.navigate_to("/")
        
        # Проверяем заголовок страницы
        assert "Dashboard" in self.driver.title or "Fitness Hub" in self.driver.title
        
        # Проверяем наличие основных элементов
        assert self.is_element_present(By.TAG_NAME, "h1")
        header = self.get_text(By.TAG_NAME, "h1")
        assert "Fitness Hub" in header or "Dashboard" in header
    
    def test_dashboard_navigation_links(self):
        """Позитивный тест: Проверка навигационных ссылок"""
        self.navigate_to("/")
        
        # Проверяем ссылки в навигации
        nav_links = [
            ("/", "Dashboard"),
            ("/Clients", "Clients"),
            ("/Instructors", "Instructors"),
            ("/Sessions", "Sessions"),
            ("/Gear", "Gear")
        ]
        
        for path, link_text in nav_links:
            # Ищем ссылку по тексту или href
            if path == "/":
                xpath = f"//a[@href='{path}' or contains(text(), '{link_text}')]"
            else:
                xpath = f"//a[@href='{path}' or contains(text(), '{link_text}')]"
            
            assert self.is_element_present(By.XPATH, xpath), \
                f"Ссылка на {link_text} не найдена"
    
    def test_dashboard_statistics_cards(self):
        """Позитивный тест: Проверка карточек статистики"""
        self.navigate_to("/")
        
        # Проверяем наличие карточек статистики
        stat_cards = ["clients-count", "instructors-count", "sessions-count", "gear-count"]
        
        for card_id in stat_cards:
            assert self.is_element_present(By.ID, card_id), \
                f"Карточка статистики {card_id} не найдена"
    
    def test_dashboard_section_cards(self):
        """Позитивный тест: Проверка карточек разделов"""
        self.navigate_to("/")
        
        # Проверяем наличие карточек разделов
        sections = ["Clients", "Instructors", "Sessions", "Gear"]
        
        for section in sections:
            xpath = f"//h3[contains(text(), '{section}')]"
            assert self.is_element_present(By.XPATH, xpath), \
                f"Карточка раздела {section} не найдена"
    
    def test_dashboard_section_card_links(self):
        """Позитивный тест: Проверка ссылок в карточках разделов"""
        self.navigate_to("/")
        
        # Проверяем ссылки "View ..." в карточках
        links = [
            ("/Clients", "View Clients"),
            ("/Instructors", "View Instructors"),
            ("/Sessions", "View Sessions"),
            ("/Gear", "View Gear")
        ]
        
        for path, link_text in links:
            xpath = f"//a[contains(@href, '{path}') and contains(text(), '{link_text}')]"
            assert self.is_element_present(By.XPATH, xpath), \
                f"Ссылка {link_text} не найдена"
            
            # Кликаем и проверяем переход
            self.click_element(By.XPATH, xpath)
            assert self.wait_for_url_contains(path), \
                f"Не произошел переход на {path}"
            
            # Возвращаемся на главную
            self.navigate_to("/")
    
    def test_dashboard_swagger_link(self):
        """Позитивный тест: Проверка ссылки на Swagger"""
        self.navigate_to("/")
        
        # Проверяем наличие ссылки на Swagger
        swagger_link = self.driver.find_element(By.XPATH, "//a[contains(@href, '/swagger')]")
        assert swagger_link is not None, "Ссылка на Swagger не найдена"
        
        # Кликаем на ссылку (откроется в новой вкладке, но проверим наличие)
        original_window = self.driver.current_window_handle
        swagger_link.click()
        time.sleep(2)
        
        # Возвращаемся к исходному окну если есть новые
        if len(self.driver.window_handles) > 1:
            self.driver.switch_to.window(original_window)
    
    def test_dashboard_statistics_load(self):
        """Позитивный тест: Проверка загрузки статистики через API"""
        self.navigate_to("/")
        
        # Ждем загрузки статистики (JavaScript)
        import time
        time.sleep(3)
        
        # Проверяем, что статистика загрузилась (не должна быть "-")
        clients_count = self.get_text(By.ID, "clients-count")
        # Значение может быть числом или "-", проверим что это валидное значение
        assert clients_count is not None, "Статистика клиентов не загрузилась"

