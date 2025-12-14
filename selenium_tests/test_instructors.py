"""
Тесты для страницы управления инструкторами (Instructors)
"""
import pytest
import time
from selenium.webdriver.common.by import By
from base_test import BaseTest


class TestInstructors(BaseTest):
    """Тесты страницы инструкторов"""
    
    def test_instructors_page_loads(self):
        """Позитивный тест: Проверка загрузки страницы инструкторов"""
        self.navigate_to("/Instructors")
        
        assert "Instructors" in self.driver.title or "Instructors" in self.get_text(By.TAG_NAME, "h1")
    
    def test_create_instructor_positive(self):
        """Позитивный тест: Создание нового инструктора с валидными данными"""
        self.navigate_to("/Instructors/Create")
        
        test_email = f"instructor_{int(time.time())}@example.com"
        
        self.send_keys(By.ID, "Instructor_FirstName", "Test")
        self.send_keys(By.ID, "Instructor_LastName", "Instructor")
        self.send_keys(By.ID, "Instructor_Email", test_email)
        self.send_keys(By.ID, "Instructor_Phone", "+1234567890")
        self.send_keys(By.ID, "Instructor_Specialization", "Yoga")
        self.send_keys(By.ID, "Instructor_ExperienceYears", "5")
        
        submit_button = self.driver.find_element(By.XPATH, "//button[@type='submit']")
        submit_button.click()
        
        # Проверяем редирект
        assert self.wait_for_url_contains("/Instructors"), \
            "После создания инструктора не произошел редирект"
    
    def test_create_instructor_negative_invalid_experience(self):
        """Негативный тест: Попытка создать инструктора с невалидным опытом"""
        self.navigate_to("/Instructors/Create")
        
        self.send_keys(By.ID, "Instructor_FirstName", "Test")
        self.send_keys(By.ID, "Instructor_LastName", "Instructor")
        self.send_keys(By.ID, "Instructor_Email", "test@example.com")
        self.send_keys(By.ID, "Instructor_Phone", "+1234567890")
        self.send_keys(By.ID, "Instructor_Specialization", "Yoga")
        self.send_keys(By.ID, "Instructor_ExperienceYears", "100")  # Больше максимума (50)
        
        submit_button = self.driver.find_element(By.XPATH, "//button[@type='submit']")
        submit_button.click()
        
        # Сервер должен вернуть ошибку валидации
        time.sleep(2)
        error_message = self.is_element_present(By.XPATH, "//div[contains(@class, 'alert-danger')]")
        assert error_message or "/Instructors/Create" in self.driver.current_url, \
            "Валидация опыта должна показывать ошибку"
    
    def test_instructors_list_displays(self):
        """Позитивный тест: Проверка отображения списка инструкторов"""
        self.navigate_to("/Instructors")
        
        has_table = self.is_element_present(By.TAG_NAME, "table")
        has_empty_state = self.is_element_present(By.XPATH, "//div[contains(@class, 'empty-state')]")
        
        assert has_table or has_empty_state, \
            "Страница должна показывать либо таблицу инструкторов, либо пустое состояние"

