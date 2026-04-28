using Microsoft.EntityFrameworkCore;

using ToDoList.Models;

namespace ToDoList.Data

{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Mession> Messions { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Data Source =.;Database = ToDoList ;Integrated Security = True; Connect Timeout = 30; Encrypt = True; Trust Server Certificate = True; ");
        }
    }
}
