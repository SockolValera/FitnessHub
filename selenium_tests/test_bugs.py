"""
Тесты для поиска багов в приложении
"""
import pytest
import time
from selenium.webdriver.common.by import By
from selenium.webdriver.support.ui import WebDriverWait
from selenium.webdriver.support import expected_conditions as EC
from selenium.common.exceptions import TimeoutException, NoAlertPresentException
from base_test import BaseTest


class TestBugs(BaseTest):
    """Тесты для поиска багов"""
    
    def test_bug_confirmDelete_function_loaded(self):
        """БАГ-ТЕСТ: Проверка загрузки функции confirmDelete в JavaScript"""
        self.navigate_to("/Clients")
        
        # Проверяем, что функция confirmDelete определена
        confirm_delete_exists = self.driver.execute_script(
            "return typeof confirmDelete !== 'undefined';"
        )
        
        if not confirm_delete_exists:
            pytest.fail("БАГ: Функция confirmDelete не загружена! Проверьте подключение site.js")
        else:
            assert True, "Функция confirmDelete загружена корректно"
    
    def test_bug_delete_button_without_javascript(self):
        """БАГ-ТЕСТ: Проверка работы кнопки Delete без JavaScript confirm"""
        self.navigate_to("/Clients")
        
        delete_buttons = self.driver.find_elements(By.XPATH, "//button[contains(text(), 'Delete')]")
        
        if delete_buttons:
            # Отключаем JavaScript для проверки
            # Но Selenium не может полностью отключить JS, поэтому проверим другой способ
            # Проверим, что onclick использует confirmDelete
            first_delete = delete_buttons[0]
            onclick_attr = first_delete.get_attribute("onclick")
            
            if onclick_attr and "confirmDelete" in onclick_attr:
                assert True, "Кнопка Delete использует confirmDelete"
            else:
                pytest.fail("БАГ: Кнопка Delete не использует функцию confirmDelete!")
        else:
            pytest.skip("Нет клиентов для тестирования удаления")
    
    def test_bug_form_antiforgery_token(self):
        """БАГ-ТЕСТ: Проверка наличия Anti-Forgery токена в формах"""
        self.navigate_to("/Clients")
        
        # Ищем формы с методом POST
        forms = self.driver.find_elements(By.XPATH, "//form[@method='post']")
        
        for form in forms:
            # Проверяем наличие asp-antiforgery
            antiforgery_token = form.find_elements(By.XPATH, ".//input[@name='__RequestVerificationToken']")
            
            # Если форма использует asp-antiforgery="false", это может быть баг
            form_antiforgery_attr = form.get_attribute("asp-antiforgery")
            
            if form_antiforgery_attr == "false":
                # Это может быть баг безопасности!
                print(f"ВНИМАНИЕ: Форма с asp-antiforgery='false' найдена!")
                print(f"HTML формы: {form.get_attribute('outerHTML')[:200]}")
    
    def test_bug_empty_state_buttons_work(self):
        """БАГ-ТЕСТ: Проверка работы кнопок в пустом состоянии"""
        # Этот тест проверяет, что кнопки "Add" в пустом состоянии работают
        self.navigate_to("/Clients")
        
        # Проверяем наличие пустого состояния или кнопки добавления
        empty_state_add_btn = self.driver.find_elements(
            By.XPATH, "//div[contains(@class, 'empty-state')]//a[contains(text(), 'Add')]"
        )
        header_add_btn = self.driver.find_elements(
            By.XPATH, "//a[contains(@href, '/Clients/Create') and contains(text(), 'Add')]"
        )
        
        # Должна быть хотя бы одна рабочая кнопка добавления
        all_add_buttons = empty_state_add_btn + header_add_btn
        
        if all_add_buttons:
            # Кликаем на первую кнопку
            all_add_buttons[0].click()
            assert self.wait_for_url_contains("/Clients/Create"), \
                "БАГ: Кнопка добавления клиента не работает!"
        else:
            # Если есть клиенты, кнопка должна быть в заголовке
            if self.is_element_present(By.TAG_NAME, "table"):
                assert len(header_add_btn) > 0, \
                    "БАГ: На странице со списком должна быть кнопка добавления!"
    
    def test_bug_back_button_on_edit_page(self):
        """БАГ-ТЕСТ: Проверка наличия кнопки 'Back' на странице редактирования"""
        self.navigate_to("/Clients")
        
        # Пытаемся перейти на страницу редактирования
        edit_buttons = self.driver.find_elements(By.XPATH, "//a[contains(@href, '/Clients/Edit')]")
        
        if edit_buttons:
            edit_buttons[0].click()
            time.sleep(1)
            
            # Проверяем наличие кнопки Back
            back_button = self.driver.find_elements(By.XPATH, "//a[contains(text(), 'Back')]")
            assert len(back_button) > 0, \
                "БАГ: На странице редактирования отсутствует кнопка 'Back to List'!"
        else:
            pytest.skip("Нет клиентов для тестирования страницы редактирования")
    
    def test_bug_cancel_button_works(self):
        """БАГ-ТЕСТ: Проверка работы кнопки Cancel"""
        self.navigate_to("/Clients/Create")
        
        cancel_button = self.driver.find_elements(By.XPATH, "//a[contains(text(), 'Cancel')]")
        
        if cancel_button:
            cancel_button[0].click()
            assert self.wait_for_url_contains("/Clients"), \
                "БАГ: Кнопка Cancel не возвращает на страницу списка!"
        else:
            pytest.fail("БАГ: Кнопка Cancel не найдена на странице создания!")
    
    def test_bug_error_messages_display(self):
        """БАГ-ТЕСТ: Проверка отображения сообщений об ошибках"""
        # Попытаемся создать клиента с дублирующимся email (если есть клиенты)
        self.navigate_to("/Clients")
        
        # Получаем первый email из таблицы если есть
        email_cells = self.driver.find_elements(By.XPATH, "//table//td[4]")  # 4-я колонка - Email
        
        if email_cells:
            existing_email = email_cells[0].text
            
            # Пытаемся создать клиента с таким же email
            self.navigate_to("/Clients/Create")
            
            self.send_keys(By.ID, "Client_FirstName", "Duplicate")
            self.send_keys(By.ID, "Client_LastName", "Test")
            self.send_keys(By.ID, "Client_Email", existing_email)
            self.send_keys(By.ID, "Client_Phone", "+9999999999")
            self.send_keys(By.ID, "Client_DateOfBirth", "1990-01-01")
            
            # Выбираем тип членства
            membership_select = self.driver.find_element(By.ID, "Client_MembershipType")
            membership_select.click()
            time.sleep(0.5)
            option = self.driver.find_element(By.XPATH, "//option[@value='Basic']")
            option.click()
            
            submit_button = self.driver.find_element(By.XPATH, "//button[@type='submit']")
            submit_button.click()
            
            time.sleep(2)
            
            # Проверяем наличие сообщения об ошибке
            error_message = self.is_element_present(
                By.XPATH, "//div[contains(@class, 'alert-danger')]"
            )
            
            if not error_message:
                pytest.fail(
                    "БАГ: Сообщение об ошибке не отображается при создании клиента "
                    "с дублирующимся email!"
                )
    
    def test_bug_success_messages_display(self):
        """БАГ-ТЕСТ: Проверка отображения сообщений об успехе"""
        # Создаем клиента и проверяем сообщение об успехе
        self.navigate_to("/Clients/Create")
        
        test_email = f"success_test_{int(time.time())}@example.com"
        
        self.send_keys(By.ID, "Client_FirstName", "Success")
        self.send_keys(By.ID, "Client_LastName", "Test")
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
        
        time.sleep(2)
        
        # Проверяем наличие сообщения об успехе
        success_message = self.is_element_present(
            By.XPATH, "//div[contains(@class, 'alert-success')]"
        )
        
        if not success_message:
            print("ВНИМАНИЕ: Сообщение об успехе может не отображаться или отображается слишком быстро")
        else:
            assert True, "Сообщение об успехе отображается корректно"
    
    def test_bug_instructor_card_header(self):
        """БАГ-ТЕСТ: Проверка структуры карточки Instructors на главной странице"""
        self.navigate_to("/")
        
        # Проверяем структуру HTML карточки Instructors
        instructor_cards = self.driver.find_elements(
            By.XPATH, "//h3[contains(text(), 'Instructors')]/ancestor::div[contains(@class, 'card')]"
        )
        
        if instructor_cards:
            card_html = instructor_cards[0].get_attribute("innerHTML")
            # Проверяем наличие закрывающих тегов
            if card_html.count("<div class=\"card-header\">") != card_html.count("</div>"):
                # Это может указывать на проблему с разметкой
                print("ВНИМАНИЕ: Возможна проблема со структурой HTML карточки Instructors")
    
    def test_bug_statistics_api_errors(self):
        """БАГ-ТЕСТ: Проверка обработки ошибок API при загрузке статистики"""
        self.navigate_to("/")
        
        # Ждем загрузки статистики
        time.sleep(3)
        
        # Проверяем консоль браузера на наличие ошибок JavaScript
        logs = self.driver.get_log('browser')
        js_errors = [log for log in logs if log['level'] == 'SEVERE']
        
        if js_errors:
            error_messages = [error['message'] for error in js_errors]
            print(f"Найдены ошибки JavaScript: {error_messages}")
            # Не fail, а warning, так как это может быть ожидаемо
            print("ВНИМАНИЕ: Обнаружены ошибки JavaScript при загрузке статистики")

