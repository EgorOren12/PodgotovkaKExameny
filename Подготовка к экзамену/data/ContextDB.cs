using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Подготовка_к_экзамену.Новая_папка;

namespace Подготовка_к_экзамену.data
{
    class ContextDB : DbContext 
    {
        public DbSet<Author> Authors { get; set; }

        public DbSet<Books> Books { get; set; }

        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=KOMPUKTER\SQLEXPRESS; Database=Nu1; Trusted_Connection=True; TrustServerCertificate=True");
        }
    }
}
