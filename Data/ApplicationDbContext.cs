using Microsoft.EntityFrameworkCore;
using TestTaskForBits.Entities; // підключаємо правильні Entity

namespace TestTaskForBitsOrchestra.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Contact> Contacts { get; set; } // ✅ Тепер працює з Entity
    }
}
