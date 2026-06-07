using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Cw34_1
{
    internal class MySqlContext : DbContext
    {
        public DbSet<Log> Logs { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseMySql("server=localhost;port=3306;database=ShopDb;user=root;password=root123;", ServerVersion.AutoDetect("server=localhost;port=3306;database=ShopDb;user=root;password=root123;"));
        }
    }
}
