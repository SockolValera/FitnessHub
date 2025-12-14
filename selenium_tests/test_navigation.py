"""
Тесты навигации по сайту
"""
import pytest
import time
from selenium.webdriver.common.by import By
from base_test import BaseTest


class TestNavigation(BaseTest):
    """Тесты навигации"""
    
    def test_navbar_links(self):
        """Позитивный тест: Проверка всех ссылок в навигационной панели"""
        self.navigate_to("/")
        
        nav_links = {
            "Dashboard": "/",
            "Clients": "/Clients",
            "Instructors": "/Instructors",
            "Sessions": "/Sessions",
            "Gear": "/Gear"
        }
        
        for link_text, expected_path in nav_links.items():
            # Ищем ссылку в навигации
            xpath = f"//nav//a[contains(text(), '{link_text}')]"
            link = self.driver.find_element(By.XPATH, xpath)
            
            assert link is not None, f"Ссылка '{link_text}' не найдена в навигации"
            
            # Кликаем и проверяем переход
            link.click()
            assert self.wait_for_url_contains(expected_path), \
                f"Клик на '{link_text}' не привел к ожидаемому пути {expected_path}"
    
    def test_breadcrumb_navigation(self):
        """Позитивный тест: Проверка навигации через breadcrumbs/кнопки 'Back'"""
        # Переходим на страницу создания
        self.navigate_to("/Clients/Create")
        
        # Проверяем наличие кнопки Back
        back_button = self.driver.find_element(By.XPATH, "//a[contains(text(), 'Back')]")
        assert back_button is not None, "Кнопка 'Back' не найдена"
        
        # Кликаем и проверяем возврат
        back_button.click()
        assert self.wait_for_url_contains("/Clients"), \
            "Кнопка 'Back' не вернула на страницу списка"
    
    def test_swagger_link_opens(self):
        """Позитивный тест: Проверка открытия Swagger документации"""
        self.navigate_to("/")
        
        swagger_link = self.driver.find_element(By.XPATH, "//a[contains(@href, '/swagger')]")
        original_window = self.driver.current_window_handle
        
        swagger_link.click()
        time.sleep(3)
        
        # Если открылась новая вкладка, переключаемся на неё
        if len(self.driver.window_handles) > 1:
            for handle in self.driver.window_handles:
                if handle != original_window:
                    self.driver.switch_to.window(handle)
                    break
        
        # Проверяем, что мы на странице Swagger
        assert "swagger" in self.driver.current_url.lower(), \
            "Ссылка на Swagger не открыла правильную страницу"

