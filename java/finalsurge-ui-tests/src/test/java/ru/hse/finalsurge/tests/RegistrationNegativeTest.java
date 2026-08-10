package ru.hse.finalsurge.tests;

import io.qameta.allure.*;
import org.testng.annotations.Test;
import ru.hse.finalsurge.base.BaseTest;
import ru.hse.finalsurge.pages.LoginPage;
import ru.hse.finalsurge.pages.RegistrationPage;

@Epic("Регистрация пользователя")
@Feature("Негативные сценарии регистрации")
@Owner("Студент")
@Link(name = "FinalSurge", url = "https://log.finalsurge.com")
public class RegistrationNegativeTest extends BaseTest {

    @Test(description = "Пустая форма регистрации - проверка обязательных полей")
    @Severity(SeverityLevel.CRITICAL)
    @Story("Валидация обязательных полей")
    public void emptyFormShouldShowRequiredErrors() {
        RegistrationPage registrationPage = new LoginPage()
                .openMainPage()  // ← ИЗМЕНИЛ ЗДЕСЬ
                .goToRegistration()
                .shouldBeOpened();

        registrationPage
                .submit()
                .shouldHaveErrorMessage()
                .errorShouldContainText("required");
    }

    @Test(description = "Невалидный email - проверка формата")
    @Severity(SeverityLevel.NORMAL)
    @Story("Валидация email")
    public void invalidEmailShouldShowFormatError() {
        RegistrationPage registrationPage = new LoginPage()
                .openMainPage()  // ← ИЗМЕНИЛ ЗДЕСЬ
                .goToRegistration()
                .shouldBeOpened();

        registrationPage
                .fillForm("Иван", "Петров", "invalid-email", "Password123!", "Password123!", true)
                .submit()
                .shouldHaveErrorMessage()
                .errorShouldContainText("valid email")
                .fieldShouldHaveError(registrationPage.getEmailField());
    }

    @Test(description = "Слишком короткий пароль")
    @Severity(SeverityLevel.NORMAL)
    @Story("Валидация пароля")
    public void shortPasswordShouldShowPolicyError() {
        RegistrationPage registrationPage = new LoginPage()
                .openMainPage()  // ← ИЗМЕНИЛ ЗДЕСЬ
                .goToRegistration()
                .shouldBeOpened();

        registrationPage
                .fillForm("Иван", "Петров", "test@example.com", "123", "123", true)
                .submit()
                .shouldHaveErrorMessage()
                .errorShouldContainText("least 8")
                .fieldShouldHaveError(registrationPage.getPasswordField());
    }

    @Test(description = "Несовпадение паролей")
    @Severity(SeverityLevel.NORMAL)
    @Story("Подтверждение пароля")
    public void mismatchedPasswordsShouldShowError() {
        RegistrationPage registrationPage = new LoginPage()
                .openMainPage()  // ← ИЗМЕНИЛ ЗДЕСЬ
                .goToRegistration()
                .shouldBeOpened();

        registrationPage
                .fillForm("Иван", "Петров", "test@example.com", "Password123!", "Different456!", true)
                .submit()
                .shouldHaveErrorMessage()
                .errorShouldContainText("do not match")
                .fieldShouldHaveError(registrationPage.getConfirmPasswordField());
    }

    @Test(description = "Отсутствие согласия с условиями")
    @Severity(SeverityLevel.MINOR)
    @Story("Согласие с условиями")
    public void termsNotAcceptedShouldPreventRegistration() {
        RegistrationPage registrationPage = new LoginPage()
                .openMainPage()  // ← ИЗМЕНИЛ ЗДЕСЬ
                .goToRegistration()
                .shouldBeOpened();

        registrationPage
                .fillForm("Иван", "Петров", "test@example.com", "Password123!", "Password123!", false)
                .submit()
                .shouldHaveErrorMessage()
                .errorShouldContainText("agree to the terms");
    }

    @Test(description = "Email с пробелами")
    @Severity(SeverityLevel.TRIVIAL)
    @Story("Валидация email")
    public void emailWithSpacesShouldShowError() {
        RegistrationPage registrationPage = new LoginPage()
                .openMainPage()  // ← ИЗМЕНИЛ ЗДЕСЬ
                .goToRegistration()
                .shouldBeOpened();

        registrationPage
                .fillForm("Иван", "Петров", "test @example.com", "Password123!", "Password123!", true)
                .submit()
                .shouldHaveErrorMessage()
                .errorShouldContainText("valid email");
    }

    @Test(description = "Пустое имя и фамилия")
    @Severity(SeverityLevel.NORMAL)
    @Story("Валидация имени")
    public void emptyNameFieldsShouldShowErrors() {
        RegistrationPage registrationPage = new LoginPage()
                .openMainPage()  // ← ИЗМЕНИЛ ЗДЕСЬ
                .goToRegistration()
                .shouldBeOpened();

        registrationPage
                .fillForm("", "", "test@example.com", "Password123!", "Password123!", true)
                .submit()
                .shouldHaveErrorMessage()
                .errorShouldContainText("required")
                .fieldShouldHaveError(registrationPage.getFirstNameField())
                .fieldShouldHaveError(registrationPage.getLastNameField());
    }

    @Test(description = "Слишком длинное имя (более 50 символов)")
    @Severity(SeverityLevel.MINOR)
    @Story("Валидация длины полей")
    public void veryLongNameShouldShowValidation() {
        String longName = "A".repeat(100);

        RegistrationPage registrationPage = new LoginPage()
                .openMainPage()  // ← ИЗМЕНИЛ ЗДЕСЬ
                .goToRegistration()
                .shouldBeOpened();

        registrationPage
                .fillForm(longName, "Петров", "test@example.com", "Password123!", "Password123!", true)
                .submit()
                .shouldHaveErrorMessage()
                .errorShouldContainText("maximum length")
                .fieldShouldHaveError(registrationPage.getFirstNameField());
    }
}