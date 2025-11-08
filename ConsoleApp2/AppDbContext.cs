using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public class AppDbContext : DbContext
    {
      private string _connectionString => "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Dialog;Integrated Security=True;Connect Timeout=30";
      public DbSet <Student> Students { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(_connectionString);
        }
         
        

    }

}
