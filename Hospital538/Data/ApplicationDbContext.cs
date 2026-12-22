using Hospital538.Models;
using Microsoft.EntityFrameworkCore;

namespace Hospital538.Data
{
    public class ApplicationDbContext : DbContext
    {
        // These are the tables in the database
        public DbSet<Specialization> Specializations { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Appointment> Appointments { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Connection string to SQL Server
            optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=Hospital538;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;");
        }
    }
}
