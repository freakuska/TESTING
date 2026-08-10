# Database Insert Console

Консольная утилита на C# и Dapper для добавления тестовых данных в SQL Server и измерения времени выборки.

Перед запуском задайте строку подключения:

```powershell
$env:CLOTH_DB_CONNECTION="Server=(localdb)\\MSSQLLocalDB;Database=Cloth;Trusted_Connection=True;TrustServerCertificate=True;"
dotnet run
```

Настоящие учётные данные не должны сохраняться в репозитории.
