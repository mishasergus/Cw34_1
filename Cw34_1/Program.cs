namespace Cw34_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (var context = new SqlServerContext()) {
                context.Database.EnsureCreated();
            }
            using (var context = new MySqlContext())
            {
                context.Database.EnsureCreated();
            }
            using (var context = new PostgreSqlContext())
            {
                context.Database.EnsureCreated();
            }
            int choice1 = -1;
            while (choice1 != 0)
            {
                Console.WriteLine("1-Add product");
                Console.WriteLine("2-Delete product");
                Console.WriteLine("0-Exit");
                choice1 = Convert.ToInt32(Console.ReadLine());
                if (choice1 == 1)
                {
                    Console.WriteLine("Enter product name:");
                    string name = Console.ReadLine();
                    Console.WriteLine("Enter product price:");
                    decimal price = Convert.ToDecimal(Console.ReadLine());
                    using (var context = new SqlServerContext())
                    {
                        context.Products.Add(new Product { 
                            Name = name, 
                            Price = price,
                            createdDate = DateOnly.FromDateTime(DateTime.Now)
                        });
                        context.SaveChanges();
                    }
                    using (var context = new MySqlContext())
                    {
                        context.Logs.Add(new Log
                        {
                            Type = "ADD",
                            Description = $"Added product: {name} with price {price}",
                            TimeOfRealisation = TimeOnly.FromDateTime(DateTime.Now)
                        });
                        context.SaveChanges();
                    }
                    using (var context = new PostgreSqlContext())
                    {
                        foreach (var log in context.Statistic)
                        {
                            log.NOfProducts += 1;
                        }
                        context.SaveChanges();
                    }
                }
                else if (choice1 == 2)
                {
                    Console.WriteLine("Enter product id to delete:");
                    int id = Convert.ToInt32(Console.ReadLine());
                    using (var context = new SqlServerContext())
                    {
                        var product = context.Products.Find(id);
                        if (product != null)
                        {
                            context.Products.Remove(product);
                        }

                        context.SaveChanges();
                        using (var context2 = new MySqlContext())
                        {
                            context2.Logs.Add(new Log
                            {
                                Type = "DELETE",
                                Description = $"Deleted product: {product.Name} with price {product.Price}",
                                TimeOfRealisation = TimeOnly.FromDateTime(DateTime.Now)
                            });
                            context2.SaveChanges();
                        }
                    }
                    using (var context = new PostgreSqlContext())
                    {
                        foreach (var log in context.Statistic)
                        {
                            log.NOfProducts -= 1;
                        }
                        context.SaveChanges();
                    }
                }
            }
        }
    }
}
