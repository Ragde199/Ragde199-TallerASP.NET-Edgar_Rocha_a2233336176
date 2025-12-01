using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Taller_ASP.NET_Web.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        // Con esta linea se indica que se creara una tabla del modelo de tareas
        public DbSet<Models.TaskItem> TaskItems { get; set; }
    }
}