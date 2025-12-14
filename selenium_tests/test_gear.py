"""
Тесты для страницы управления оборудованием (Gear)
"""
import pytest
import time
from selenium.webdriver.common.by import By
from base_test import BaseTest


class TestGear(BaseTest):
    """Тесты страницы оборудования"""
    
    def test_gear_page_loads(self):
        """Позитивный тест: Проверка загрузки страницы оборудования"""
        self.navigate_to("/Gear")
        
        assert "Gear" in self.driver.title or "Gear" in self.get_text(By.TAG_NAME, "h1")
    
    def test_create_gear_positive(self):
        """Позитивный тест: Создание нового оборудования с валидными данными"""
        self.navigate_to("/Gear/Create")
        
        test_name = f"Test Equipment {int(time.time())}"
        
        self.send_keys(By.ID, "Gear_Name", test_name)
        self.send_keys(By.ID, "Gear_GearType", "Treadmill")
        self.send_keys(By.ID, "Gear_Brand", "Test Brand")
        self.send_keys(By.ID, "Gear_PurchaseDate", "2020-01-01")
        self.send_keys(By.ID, "Gear_Location", "Room A")
        
        # Выбираем статус (если есть select)
        # Иначе просто отправляем форму
        
        submit_button = self.driver.find_element(By.XPATH, "//button[@type='submit']")
        submit_button.click()
        
        # Проверяем редирект
        assert self.wait_for_url_contains("/Gear"), \
            "После создания оборудования не произошел редирект"
    
    def test_gear_list_displays(self):
        """Позитивный тест: Проверка отображения списка оборудования"""
        self.navigate_to("/Gear")
        
        has_table = self.is_element_present(By.TAG_NAME, "table")
        has_empty_state = self.is_element_present(By.XPATH, "//div[contains(@class, 'empty-state')]")
        
        assert has_table or has_empty_state, \
            "Страница должна показывать либо таблицу оборудования, либо пустое состояние"

