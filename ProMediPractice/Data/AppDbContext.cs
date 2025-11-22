using Microsoft.EntityFrameworkCore;
using ProMediPractice.Models;

namespace ProMediPractice.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<SurgeryDepartments> surgeryDepartments {  get; set; }
        public DbSet<PatientFeedBacks> patientFeedBacks { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    }
}