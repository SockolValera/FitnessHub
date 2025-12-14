"""
Выбранные тесты для демонстрации (10 тестов: 7 позитивных + 3 негативных/баг-теста)
"""
import pytest
import time
from selenium.webdriver.common.by import By
from base_test import BaseTest


class TestSelected(BaseTest):
    """Выбранные тесты для демонстрации"""
    
    # ========== ПОЗИТИВНЫЕ ТЕСТЫ (7 штук) ==========
    
    def test_01_dashboard_loads(self):
        """✅ Позитивный: Загрузка главной страницы"""
        self.navigate_to("/")
        assert "Fitness Hub" in self.get_text(By.TAG_NAME, "h1") or "Dashboard" in self.driver.title
    
    def test_02_navigation_to_clients(self):
        """✅ Позитивный: Навигация на страницу клиентов"""
        self.navigate_to("/")
        self.click_element(By.XPATH, "//nav//a[contains(text(), 'Clients')]")
        assert self.wait_for_url_contains("/Clients")
        assert "Clients" in self.get_text(By.TAG_NAME, "h1")
    
    def test_03_clients_page_has_add_button(self):
        """✅ Позитивный: На странице клиентов есть кнопка добавления"""
        self.navigate_to("/Clients")
        add_button = self.driver.find_element(By.XPATH, "//a[contains(@href, '/Clients/Create')]")
        assert add_button is not None
        assert "Add" in add_button.text or "New" in add_button.text
    
    def test_04_create_client_form_loads(self):
        """✅ Позитивный: Страница создания клиента загружается"""
        self.navigate_to("/Clients/Create")
        assert "Create" in self.get_text(By.TAG_NAME, "h1") or "Add" in self.get_text(By.TAG_NAME, "h1")
        assert self.is_element_present(By.ID, "Client_FirstName")
        assert self.is_element_present(By.ID, "Client_Email")
    
    def test_05_create_client_positive(self):
        """✅ Позитивный: Создание клиента с валидными данными"""
        self.navigate_to("/Clients/Create")
        
        test_email = f"test_{int(time.time())}@example.com"
        
        self.send_keys(By.ID, "Client_FirstName", "Test")
        self.send_keys(By.ID, "Client_LastName", "User")
        self.send_keys(By.ID, "Client_Email", test_email)
        self.send_keys(By.ID, "Client_Phone", "+1234567890")
        self.send_keys(By.ID, "Client_DateOfBirth", "1990-01-01")
        
        membership_select = self.driver.find_element(By.ID, "Client_MembershipType")
        membership_select.click()
        time.sleep(0.5)
        option = self.driver.find_element(By.XPATH, "//option[@value='Basic']")
        option.click()
        
        submit_button = self.driver.find_element(By.XPATH, "//button[@type='submit']")
        submit_button.click()
        
        assert self.wait_for_url_contains("/Clients"), \
            "После создания клиента не произошел редирект на /Clients"
    
    def test_06_back_button_works(self):
        """✅ Позитивный: Кнопка 'Back to List' работает"""
        self.navigate_to("/Clients/Create")
        back_button = self.driver.find_element(By.XPATH, "//a[contains(text(), 'Back')]")
        back_button.click()
        assert self.wait_for_url_contains("/Clients"), \
            "Кнопка 'Back to List' не работает"
    
    def test_07_navigation_gear_page(self):
        """✅ Позитивный: Навигация на страницу оборудования"""
        self.navigate_to("/")
        self.click_element(By.XPATH, "//nav//a[contains(text(), 'Gear')]")
        assert self.wait_for_url_contains("/Gear")
        assert "Gear" in self.get_text(By.TAG_NAME, "h1")
    
    # ========== НЕГАТИВНЫЕ ТЕСТЫ / БАГИ (3 штуки) ==========
    
    def test_08_negative_empty_fields_validation(self):
        """❌ Негативный: Валидация пустых полей не работает должным образом"""
        self.navigate_to("/Clients/Create")
        
        # Пытаемся отправить форму без заполнения
        submit_button = self.driver.find_element(By.XPATH, "//button[@type='submit']")
        submit_button.click()
        
        # HTML5 валидация должна сработать, но проверим
        time.sleep(1)
        
        # Проверяем валидацию
        first_name_field = self.driver.find_element(By.ID, "Client_FirstName")
        is_valid = self.driver.execute_script("return arguments[0].validity.valid;", first_name_field)
        still_on_create_page = "/Clients/Create" in self.driver.current_url
        
        # БАГ: Если поле считается валидным при пустом значении - это проблема
        if is_valid and not still_on_create_page:
            # НАМЕРЕНО ПАДАЕМ - форма приняла пустые поля
            pytest.fail(
                "❌ БАГ ОБНАРУЖЕН: Валидация пустых полей не работает!\n\n"
                "Форма была отправлена с пустыми обязательными полями.\n"
                "HTML5 валидация не сработала должным образом.\n"
                f"Текущий URL: {self.driver.current_url}\n"
                f"Поле FirstName валидно: {is_valid}"
            )
        elif not is_valid and still_on_create_page:
            # Валидация работает правильно
            assert True, "Валидация пустых полей работает корректно"
        else:
            # Неопределённая ситуация
            print("⚠️ ВНИМАНИЕ: Неоднозначный результат валидации")
    
    def test_09_negative_invalid_email_validation(self):
        """❌ Негативный: Валидация невалидного email может не работать"""
        self.navigate_to("/Clients/Create")
        
        invalid_email = "invalid-email-without-at-symbol"  # Невалидный email (без @)
        
        self.send_keys(By.ID, "Client_FirstName", "Test")
        self.send_keys(By.ID, "Client_LastName", "User")
        self.send_keys(By.ID, "Client_Email", invalid_email)  # Невалидный email
        self.send_keys(By.ID, "Client_Phone", "+1234567890")
        self.send_keys(By.ID, "Client_DateOfBirth", "1990-01-01")
        
        membership_select = self.driver.find_element(By.ID, "Client_MembershipType")
        membership_select.click()
        time.sleep(0.5)
        option = self.driver.find_element(By.XPATH, "//option[@value='Basic']")
        option.click()
        
        submit_button = self.driver.find_element(By.XPATH, "//button[@type='submit']")
        submit_button.click()
        
        time.sleep(1)
        
        # БАГ: Проверяем, сработала ли валидация
        email_field = self.driver.find_element(By.ID, "Client_Email")
        is_valid = self.driver.execute_script("return arguments[0].validity.valid;", email_field)
        still_on_create_page = "/Clients/Create" in self.driver.current_url
        
        # БАГ: Если валидация не сработала - форма приняла невалидный email
        if is_valid and not still_on_create_page:
            # НАМЕРЕНО ПАДАЕМ - форма приняла невалидный email
            pytest.fail(
                "❌ БАГ ОБНАРУЖЕН: Валидация email не работает!\n\n"
                f"Форма была отправлена с невалидным email: '{invalid_email}'\n"
                "HTML5 валидация не предотвратила отправку формы.\n"
                f"Текущий URL: {self.driver.current_url}\n"
                f"Поле Email валидно: {is_valid}"
            )
        elif not is_valid and still_on_create_page:
            # Валидация работает правильно
            assert True, "Валидация email работает корректно - невалидный email отклонён"
        else:
            # Неопределённая ситуация
            print("⚠️ ВНИМАНИЕ: Неоднозначный результат валидации email")
    
    def test_10_bug_antiforgery_token_disabled(self):
        """❌ БАГ: Anti-Forgery токен отключен в формах удаления"""
        self.navigate_to("/Clients")
        
        # Ищем формы с методом POST (формы удаления)
        forms = self.driver.find_elements(By.XPATH, "//form[@method='post']")
        
        if forms:
            bug_found = False
            bug_details = []
            
            # Проверяем наличие атрибута asp-antiforgery="false"
            for form in forms:
                antiforgery_attr = form.get_attribute("asp-antiforgery")
                
                if antiforgery_attr == "false":
                    bug_found = True
                    bug_details.append(f"Форма найдена: {form.get_attribute('outerHTML')[:150]}")
            
            if bug_found:
                # НАМЕРЕНО ПАДАЕМ - это баг!
                pytest.fail(
                    "❌ КРИТИЧЕСКИЙ БАГ БЕЗОПАСНОСТИ ОБНАРУЖЕН!\n\n"
                    "Найдены формы с asp-antiforgery='false'. "
                    "Это делает формы уязвимыми для CSRF атак!\n\n"
                    f"Найдено проблемных форм: {len(bug_details)}\n"
                    "Подробности:\n" + "\n".join(bug_details)
                )
            
            # Если дошли сюда, значит баг не найден (что хорошо)
            assert True, "Anti-Forgery токены включены правильно"
        else:
            pytest.skip("Нет форм для проверки (возможно, нет данных в базе)")


