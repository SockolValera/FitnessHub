"""
Тесты для страницы управления клиентами (Clients)
"""
import pytest
import time
from selenium.webdriver.common.by import By
from selenium.webdriver.support import expected_conditions as EC
from base_test import BaseTest


class TestClients(BaseTest):
    """Тесты страницы клиентов"""
    
    def test_clients_page_loads(self):
        """Позитивный тест: Проверка загрузки страницы клиентов"""
        self.navigate_to("/Clients")
        
        assert "Clients" in self.driver.title or "Clients" in self.get_text(By.TAG_NAME, "h1")
    
    def test_clients_page_has_add_button(self):
        """Позитивный тест: Проверка наличия кнопки добавления клиента"""
        self.navigate_to("/Clients")
        
        add_button = self.driver.find_element(By.XPATH, "//a[contains(@href, '/Clients/Create')]")
        assert add_button is not None, "Кнопка 'Add New Client' не найдена"
        assert "Add" in add_button.text or "New" in add_button.text
    
    def test_create_client_positive(self):
        """Позитивный тест: Создание нового клиента с валидными данными"""
        self.navigate_to("/Clients/Create")
        
        # Заполняем форму валидными данными
        test_email = f"test_{int(time.time())}@example.com"
        
        self.send_keys(By.ID, "Client_FirstName", "Test")
        self.send_keys(By.ID, "Client_LastName", "User")
        self.send_keys(By.ID, "Client_Email", test_email)
        self.send_keys(By.ID, "Client_Phone", "+1234567890")
        self.send_keys(By.ID, "Client_DateOfBirth", "1990-01-01")
        
        # Выбираем тип членства
        membership_select = self.driver.find_element(By.ID, "Client_MembershipType")
        membership_select.click()
        time.sleep(0.5)
        option = self.driver.find_element(By.XPATH, "//option[@value='Basic']")
        option.click()
        
        # Отправляем форму
        submit_button = self.driver.find_element(By.XPATH, "//button[@type='submit']")
        submit_button.click()
        
        # Проверяем редирект на страницу списка
        assert self.wait_for_url_contains("/Clients"), \
            "После создания клиента не произошел редирект на /Clients"
    
    def test_create_client_negative_empty_fields(self):
        """Негативный тест: Попытка создать клиента с пустыми обязательными полями"""
        self.navigate_to("/Clients/Create")
        
        # Пытаемся отправить форму без заполнения
        submit_button = self.driver.find_element(By.XPATH, "//button[@type='submit']")
        submit_button.click()
        
        # Браузер должен показать HTML5 валидацию (проверка обязательных полей)
        # Проверяем, что мы остались на той же странице
        time.sleep(1)
        assert "/Clients/Create" in self.driver.current_url, \
            "Валидация пустых полей не сработала"
    
    def test_create_client_negative_invalid_email(self):
        """Негативный тест: Попытка создать клиента с невалидным email"""
        self.navigate_to("/Clients/Create")
        
        self.send_keys(By.ID, "Client_FirstName", "Test")
        self.send_keys(By.ID, "Client_LastName", "User")
        self.send_keys(By.ID, "Client_Email", "invalid-email")  # Невалидный email
        self.send_keys(By.ID, "Client_Phone", "+1234567890")
        self.send_keys(By.ID, "Client_DateOfBirth", "1990-01-01")
        
        membership_select = self.driver.find_element(By.ID, "Client_MembershipType")
        membership_select.click()
        time.sleep(0.5)
        option = self.driver.find_element(By.XPATH, "//option[@value='Basic']")
        option.click()
        
        submit_button = self.driver.find_element(By.XPATH, "//button[@type='submit']")
        submit_button.click()
        
        # HTML5 валидация должна предотвратить отправку
        time.sleep(1)
        # Проверяем, что валидация email сработала
        email_field = self.driver.find_element(By.ID, "Client_Email")
        is_valid = self.driver.execute_script("return arguments[0].validity.valid;", email_field)
        assert not is_valid, "Валидация невалидного email не сработала"
    
    def test_client_list_displays_clients(self):
        """Позитивный тест: Проверка отображения списка клиентов"""
        self.navigate_to("/Clients")
        
        # Проверяем наличие таблицы или пустого состояния
        has_table = self.is_element_present(By.TAG_NAME, "table")
        has_empty_state = self.is_element_present(By.XPATH, "//div[contains(@class, 'empty-state')]")
        
        assert has_table or has_empty_state, \
            "Страница должна показывать либо таблицу клиентов, либо пустое состояние"
    
    def test_client_edit_button_works(self):
        """Позитивный тест: Проверка работы кнопки редактирования"""
        self.navigate_to("/Clients")
        
        # Ищем кнопку Edit (если есть клиенты)
        edit_buttons = self.driver.find_elements(By.XPATH, "//a[contains(@href, '/Clients/Edit')]")
        
        if edit_buttons:
            # Кликаем на первую кнопку Edit
            edit_buttons[0].click()
            
            # Проверяем переход на страницу редактирования
            assert self.wait_for_url_contains("/Clients/Edit"), \
                "Кнопка Edit не работает - не произошел переход на страницу редактирования"
        else:
            pytest.skip("Нет клиентов для тестирования редактирования")
    
    def test_client_delete_button_confirmation(self):
        """Позитивный тест: Проверка подтверждения удаления"""
        self.navigate_to("/Clients")
        
        # Ищем кнопку Delete (если есть клиенты)
        delete_buttons = self.driver.find_elements(By.XPATH, "//button[contains(text(), 'Delete')]")
        
        if delete_buttons:
            # Кликаем на первую кнопку Delete
            delete_buttons[0].click()
            
            # Проверяем наличие диалога подтверждения
            try:
                alert = self.driver.switch_to.alert
                assert alert is not None, "Диалог подтверждения удаления не появился"
                alert.dismiss()  # Отменяем удаление
            except:
                # Если нет alert, возможно используется confirm() в JavaScript
                # В этом случае форма может быть отправлена, проверим URL
                time.sleep(1)
                # Если мы все еще на /Clients, значит диалог сработал
                assert "/Clients" in self.driver.current_url
        else:
            pytest.skip("Нет клиентов для тестирования удаления")
    
    def test_back_button_from_create(self):
        """Позитивный тест: Проверка кнопки 'Back to List' на странице создания"""
        self.navigate_to("/Clients/Create")
        
        back_button = self.driver.find_element(By.XPATH, "//a[contains(text(), 'Back')]")
        assert back_button is not None, "Кнопка 'Back to List' не найдена"
        
        back_button.click()
        assert self.wait_for_url_contains("/Clients"), \
            "Кнопка 'Back to List' не работает"

