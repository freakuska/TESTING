using Dapper;               
using Microsoft.Data.SqlClient;  
using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace TestingBD
{
    public class InsertData
    {
        public static string ConnectionString =>
            Environment.GetEnvironmentVariable("CLOTH_DB_CONNECTION")
            ?? throw new InvalidOperationException(
                "Не задана переменная окружения CLOTH_DB_CONNECTION.");

        public static async Task InsertTestDataAsync()
        {
            using var connection = new Microsoft.Data.SqlClient.SqlConnection(ConnectionString);
            await connection.OpenAsync();

            var items = Enumerable.Range(0, 100).Select(i => new
            {
                Артикул = $"ART{i}",
                Наименование = $"Товар{i}",
                Ширина = 10 + i,
                Длина = 20 + i,
                Изображение = "image.jpg",
                Комментарий = "Тест"
            });

            string query = @"INSERT INTO [dbo].[Изделие$] 
                           (Артикул, Наименование, Ширина, Длина, Изображение, Комментарий) 
                            VALUES (@Артикул, @Наименование, @Ширина, @Длина, @Изображение, @Комментарий)";

         
            var rowsAffected = await connection.ExecuteAsync(query, items);
            Console.WriteLine($"Вставлено {rowsAffected} записей.");
        }

        public static async Task RetrieveDataAsync()
        {
            using var connection = new Microsoft.Data.SqlClient.SqlConnection(ConnectionString);
            await connection.OpenAsync();

            var stopwatch = Stopwatch.StartNew();

            string query = "SELECT * FROM [dbo].[Изделие$]";
            var items = await connection.QueryAsync<dynamic>(query);  

            stopwatch.Stop();
            Console.WriteLine($"Выборка завершена за {stopwatch.ElapsedMilliseconds} мс.");
            Console.WriteLine($"Всего записей: {items.Count()}");
            Console.WriteLine("Список записей:");

            foreach (var item in items)
            {
                Console.WriteLine($"Артикул: {item.Артикул}, Наименование: {item.Наименование}, " +
                                $"Ширина: {item.Ширина}, Длина: {item.Длина}");
            }
        }
    }

    class Program
    {
        static async Task Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            try
            {
                await InsertData.InsertTestDataAsync();
                Console.WriteLine();
                await InsertData.RetrieveDataAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Console.WriteLine("\nНажмите любую клавишу...");
            Console.ReadKey();
        }
    }
}
