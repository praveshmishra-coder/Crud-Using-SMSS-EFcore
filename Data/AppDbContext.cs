using CRUD_Applications.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace CRUD_Applications.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Student> Students { get; set; } // Table name: Students
    }
}
