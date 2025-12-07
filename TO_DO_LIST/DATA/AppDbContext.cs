using Microsoft.EntityFrameworkCore;
using TO_DO_LIST.modelos;

namespace TO_DO_LIST.DATA;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions Options  )  : base(Options)
    {
        
    }

    public DbSet<TodoItem> TodoItems { get; set; }

}
