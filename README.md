# Learning Projects

Подборка учебных проектов по автоматизации тестирования и разработке на C# и Java.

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
| [The Internet UI Tests](java/the-internet-ui-tests) | Java, Selenium, TestNG | Позитивные и негативные сценарии авторизации и работа с checkbox |
| [Herokuapp UI Tests](java/herokuapp-ui-tests) | Java, Selenium, TestNG | Dropdown, hover, уведомления, ввод и динамические элементы |
| [DemoQA Allure Tests](java/demoqa-allure-tests) | Java, Selenium, TestNG, Allure | Тестирование alert, iframe и текстовых форм с отчётами |
| [DemoQA Extended UI Tests](java/demoqa-extended-ui-tests) | Java, Selenium, TestNG | Расширенный набор Page Object, включая Date Picker |
| [FinalSurge UI Tests](java/finalsurge-ui-tests) | Java, Selenium, TestNG, Allure | Авторизация, регистрация и негативные UI-сценарии |

## Происхождение работ

В репозиторий перенесено полезное содержимое из `Lab7`, `Lab9`, `Lab11`, `Lab12`, `Lab13`, `Lab14-16`, `lab17`, `Lab18`, `Lab1922`, `RegrassionLab`, `okak` и `AnnaAndSashaTest`. Полные дубликаты не добавлялись повторно.

Репозиторий `updater` в объединение не входит и остаётся самостоятельным проектом.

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
