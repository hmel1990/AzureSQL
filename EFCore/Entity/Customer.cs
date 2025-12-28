using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzureSQL.EFCore.Entity
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }

        public List<Order> Orders { get; set; } = new();

        public static async Task AddCustomers(AppDBContext db)
        {
            var customers = new List<Customer>
            {
                new Customer
                {
                    Name = "Иван",
                    Surname = "Иванов",
                    Email = "ivan.ivanov@mail.com",
                    PhoneNumber = "+7-900-111-22-33"
                },
                new Customer
                {
                    Name = "Анна",
                    Surname = "Петрова",
                    Email = "anna.petrova@mail.com",
                    PhoneNumber = "+7-900-444-55-66"
                },
                new Customer
                {
                    Name = "Сергей",
                    Surname = "Смирнов",
                    Email = "sergey.smirnov@mail.com",
                    PhoneNumber = "+7-900-777-88-99"
                }
            };
            db.Customers.AddRange(customers);
            await db.SaveChangesAsync();


        }
    }
}
