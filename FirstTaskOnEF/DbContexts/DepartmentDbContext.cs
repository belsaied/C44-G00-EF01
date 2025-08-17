using FirstTaskOnEF.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstTaskOnEF.DbContexts
{
    internal class DepartmentDbContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=localhost;Database=FirstDept;Trusted_Connection=True;TrustServerCertificate=True;");

        }
        public DbSet<Employee> Employees { get; set; }
    }
}
