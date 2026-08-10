package ru.hse.finalsurge.pages;

import com.codeborne.selenide.SelenideElement;
import io.qameta.allure.Step;

import static com.codeborne.selenide.Condition.*;
import static com.codeborne.selenide.Selenide.*;

public class RegistrationPage {

    private final SelenideElement firstName = $("#FirstName");
    private final SelenideElement lastName = $("#LastName");
    private final SelenideElement email = $("#EmailAddress");
    private final SelenideElement password = $("#Password");
    private final SelenideElement confirmPassword = $("#ConfirmPassword");
    private final SelenideElement termsCheckbox = $("#AgreeToTerms");
    private final SelenideElement registerButton = $("#register-btn");
    private final SelenideElement errorContainer = $(".validation-summary-errors");

    @Step("Проверить, что форма регистрации открыта")
    public RegistrationPage shouldBeOpened() {
        registerButton.shouldBe(visible);
        return this;
    }

    @Step("Заполнить все поля формы")
    public RegistrationPage fillForm(String firstName, String lastName,
                                     String email, String password,
                                     String confirmPassword, boolean acceptTerms) {
        if (firstName != null) this.firstName.setValue(firstName);
        if (lastName != null) this.lastName.setValue(lastName);
        if (email != null) this.email.setValue(email);
        if (password != null) this.password.setValue(password);
        if (confirmPassword != null) this.confirmPassword.setValue(confirmPassword);
        if (acceptTerms) this.termsCheckbox.scrollTo().click();
        return this;
    }

    @Step("Отправить форму регистрации")
    public RegistrationPage submit() {
        registerButton.scrollTo().shouldBe(enabled).click();
        return this;
    }

    @Step("Проверить наличие сообщения об ошибке")
    public RegistrationPage shouldHaveErrorMessage() {
        errorContainer.shouldBe(visible);
        return this;
    }

    @Step("Проверить, что ошибка содержит текст: {expectedText}")
    public RegistrationPage errorShouldContainText(String expectedText) {
        errorContainer.shouldHave(text(expectedText));
        return this;
    }

    @Step("Проверить подсветку поля с ошибкой")
    public RegistrationPage fieldShouldHaveError(SelenideElement field) {
        field.shouldHave(cssClass("input-validation-error"));
        return this;
    }

    // Геттеры для полей
    public SelenideElement getFirstNameField() { return firstName; }
    public SelenideElement getLastNameField() { return lastName; }
    public SelenideElement getEmailField() { return email; }
    public SelenideElement getPasswordField() { return password; }
    public SelenideElement getConfirmPasswordField() { return confirmPassword; }
    public SelenideElement getTermsCheckbox() { return termsCheckbox; }
}