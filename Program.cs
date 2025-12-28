using AzureSQL.EFCore.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace AzureSQL
{
    internal class Program
    {
        static async Task Main()
        {
            var configuration = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json").Build();
            string connectionString = configuration.GetConnectionString("DefaultConnection");
            var options = new DbContextOptionsBuilder<AppDBContext>().UseSqlServer(connectionString).Options;

            using var db = new AppDBContext(options);

            if (await db.Database.CanConnectAsync())
            {
                Console.WriteLine("Подключение успешно!");
            }
            else
            {
                Console.WriteLine("Не удалось подключиться к БД");
                return;
            }

            //Заполняем пользователями БД
            await Customer.AddCustomers(db);



            var customers = await db.Customers.ToListAsync();
            if (customers.Count == 0)
            {
                Console.WriteLine("Нет данных для отображения.");
                return;
            }
            foreach (var customer in customers)
            {
                Console.WriteLine($"ID: {customer.CustomerId}, Name: {customer.Name}, Email: {customer.Email}");
            }
        }
    }
}
