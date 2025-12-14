"""
Тесты для страницы управления сессиями (Sessions)
"""
import pytest
import time
from selenium.webdriver.common.by import By
from base_test import BaseTest


class TestSessions(BaseTest):
    """Тесты страницы сессий"""
    
    def test_sessions_page_loads(self):
        """Позитивный тест: Проверка загрузки страницы сессий"""
        self.navigate_to("/Sessions")
        
        assert "Sessions" in self.driver.title or "Sessions" in self.get_text(By.TAG_NAME, "h1")
    
    def test_create_session_positive(self):
        """Позитивный тест: Создание новой сессии с валидными данными"""
        self.navigate_to("/Sessions/Create")
        
        # Заполняем форму
        # Используем ID = 1 для клиента (предполагаем, что он существует)
        self.send_keys(By.ID, "Session_ClientId", "1")
        self.send_keys(By.ID, "Session_SessionDate", "2025-12-31")  # Будущая дата
        self.send_keys(By.ID, "Session_StartTime", "10:00")
        self.send_keys(By.ID, "Session_DurationMinutes", "60")
        self.send_keys(By.ID, "Session_SessionType", "Cardio")
        self.send_keys(By.ID, "Session_Notes", "Test session")
        
        # Отправляем форму
        submit_button = self.driver.find_element(By.XPATH, "//button[@type='submit']")
        submit_button.click()
        
        # Проверяем редирект
        assert self.wait_for_url_contains("/Sessions"), \
            "После создания сессии не произошел редирект"
    
    def test_create_session_negative_invalid_duration(self):
        """Негативный тест: Попытка создать сессию с невалидной длительностью"""
        self.navigate_to("/Sessions/Create")
        
        self.send_keys(By.ID, "Session_ClientId", "1")
        self.send_keys(By.ID, "Session_SessionDate", "2025-12-31")
        self.send_keys(By.ID, "Session_StartTime", "10:00")
        self.send_keys(By.ID, "Session_DurationMinutes", "10")  # Меньше минимума (15)
        self.send_keys(By.ID, "Session_SessionType", "Cardio")
        
        submit_button = self.driver.find_element(By.XPATH, "//button[@type='submit']")
        submit_button.click()
        
        # HTML5 валидация должна сработать
        time.sleep(1)
        duration_field = self.driver.find_element(By.ID, "Session_DurationMinutes")
        is_valid = self.driver.execute_script("return arguments[0].validity.valid;", duration_field)
        assert not is_valid, "Валидация минимальной длительности не сработала"
    
    def test_create_session_negative_past_date(self):
        """Негативный тест: Попытка создать сессию с датой в прошлом"""
        self.navigate_to("/Sessions/Create")
        
        # Используем дату в прошлом
        past_date = "2020-01-01"
        self.send_keys(By.ID, "Session_ClientId", "1")
        self.send_keys(By.ID, "Session_SessionDate", past_date)
        self.send_keys(By.ID, "Session_StartTime", "10:00")
        self.send_keys(By.ID, "Session_DurationMinutes", "60")
        self.send_keys(By.ID, "Session_SessionType", "Cardio")
        
        submit_button = self.driver.find_element(By.XPATH, "//button[@type='submit']")
        submit_button.click()
        
        # Сервер должен вернуть ошибку (проверяем наличие сообщения об ошибке)
        time.sleep(2)
        error_message = self.is_element_present(By.XPATH, "//div[contains(@class, 'alert-danger')]")
        # Если есть ошибка - это ожидаемо (валидация работает)
        # Если нет - возможно валидация на клиенте не работает
        assert error_message or "/Sessions/Create" in self.driver.current_url, \
            "Валидация даты в прошлом должна показывать ошибку или не позволять отправить форму"
    
    def test_sessions_list_displays(self):
        """Позитивный тест: Проверка отображения списка сессий"""
        self.navigate_to("/Sessions")
        
        has_table = self.is_element_present(By.TAG_NAME, "table")
        has_empty_state = self.is_element_present(By.XPATH, "//div[contains(@class, 'empty-state')]")
        
        assert has_table or has_empty_state, \
            "Страница должна показывать либо таблицу сессий, либо пустое состояние"

