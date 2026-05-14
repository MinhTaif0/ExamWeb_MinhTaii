using Microsoft.EntityFrameworkCore;
using ExamWeb_MinhTaii.Models;

namespace ExamWeb_MinhTaii.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<DiaNhac> DiaNhacs { get; set; }
    }
}
