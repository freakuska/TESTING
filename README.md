# QA Automation Portfolio

Портфолио учебных проектов Анны Енгалычевой по автоматизации тестирования и разработке на C# и Java.

Репозиторий объединяет учебные работы в единую понятную структуру. Служебные каталоги, результаты сборки и сгенерированные Allure-отчёты исключены. Исходный код сгруппирован по языкам и назначению.

## Проекты

| Проект | Стек | Что демонстрирует |
| --- | --- | --- |
| [Order System](csharp/order-system) | C#, .NET, MSTest | Unit-тесты бизнес-логики оформления и оплаты заказов |
| [Password Validator](csharp/password-validator) | C#, .NET, MSTest | Проверка требований к паролю и параметризованные тесты |
| [Testing Frameworks Comparison](csharp/testing-frameworks-comparison) | C#, MSTest, NUnit, xUnit | Одинаковые сценарии, реализованные в трёх тестовых фреймворках |
| [Contact Manager](csharp/contact-manager) | C#, WinForms, MSTest | Управление контактами и тестирование бизнес-логики |
| [Database Insert Console](csharp/database-insert-console) | C#, ADO.NET | Консольная работа с вводом и сохранением данных |
| [Regression Lab](csharp/regression-lab) | C#, .NET, MSTest | Регрессионные тесты вычислений, дат и обработки строк |
| [C# Fundamentals Collection](csharp/fundamentals-collection) | C#, .NET | Набор базовых задач по массивам, вычислениям и работе с файлами |
| [SauceDemo UI Tests](java/saucedemo-ui-tests) | Java, Selenium, TestNG | Page Object, авторизация, корзина и оформление заказа |
| [DemoQA UI Tests](java/demoqa-ui-tests) | Java, Selenide, TestNG, Allure | Работа с формами, окнами, alert-диалогами и загрузкой файлов |
| [FinalSurge UI Tests](java/finalsurge-ui-tests) | Java, Selenium, TestNG, Allure | Авторизация, регистрация и негативные UI-сценарии |

Дополнительные лабораторные сохранены в [`java/archive`](java/archive), чтобы не перегружать основную витрину повторяющимися UI-сценариями.

## Происхождение работ

В репозиторий перенесено полезное содержимое из `Lab7`, `Lab9`, `Lab11`, `Lab12`, `Lab13`, `Lab14-16`, `lab17`, `Lab18`, `Lab1922`, `RegrassionLab`, `okak` и `AnnaAndSashaTest`. Полные дубликаты не добавлялись повторно.

Репозиторий `updater` в объединение не входит и остаётся самостоятельным проектом.

## Запуск

Для C#-проектов требуется .NET 8 SDK. Перейдите в каталог нужного проекта и выполните:

```bash
dotnet test
```

Для Java-проектов требуются JDK 17, Maven и Chrome. Перейдите в каталог проекта и выполните:

```bash
mvn test
```

UI-тестам требуется установленный браузер Chrome.

## Автоматическая проверка

GitHub Actions проверяет сборку и unit-тесты .NET-проектов, а также компиляцию Maven-проектов. UI-тесты запускаются вручную, поскольку зависят от браузера и доступности внешних сайтов.

## Автор

Анна Енгалычева — [GitHub](https://github.com/freakuska)
