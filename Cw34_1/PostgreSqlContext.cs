using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace Cw34_1
{
    internal class PostgreSqlContext : DbContext
    {
        public DbSet<Statistics> Statistic { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=ShopDb;Username=postgres;Password=postgres123;");
        }
    }
}
