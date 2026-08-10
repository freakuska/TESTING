# Learning Projects

Подборка учебных проектов Анны Енгалычевой по автоматизации тестирования и разработке на C# и Java.

Репозиторий объединяет небольшие лабораторные работы в понятную структуру. Здесь оставлены только примеры, которые показывают практические навыки: unit-тестирование, сравнение тестовых фреймворков, Page Object и UI-автоматизацию.

## Проекты

| Проект | Стек | Что демонстрирует |
| --- | --- | --- |
| [Order System](csharp/order-system) | C#, .NET, MSTest | Unit-тесты бизнес-логики оформления и оплаты заказов |
| [Password Validator](csharp/password-validator) | C#, .NET, MSTest | Проверка требований к паролю и параметризованные тесты |
| [Testing Frameworks Comparison](csharp/testing-frameworks-comparison) | C#, MSTest, NUnit, xUnit | Одинаковые сценарии, реализованные в трёх тестовых фреймворках |
| [SauceDemo UI Tests](java/saucedemo-ui-tests) | Java, Selenium, TestNG | Page Object, авторизация, корзина и оформление заказа |
| [DemoQA UI Tests](java/demoqa-ui-tests) | Java, Selenide, TestNG, Allure | Работа с формами, окнами, alert-диалогами и загрузкой файлов |

## Запуск

Для C#-проектов откройте соответствующий solution-файл и выполните:

```bash
dotnet test
```

Для Java-проектов перейдите в каталог проекта и выполните:

```bash
mvn test
```

UI-тестам требуется установленный браузер Chrome.

## Автор

Анна Енгалычева — [GitHub](https://github.com/freakuska)
