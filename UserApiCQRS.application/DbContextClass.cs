using Microsoft.EntityFrameworkCore;
using UserApiCQRS.Domain;

public partial class DbContextClass : DbContext
{
    public DbContextClass()
    {
    }

    public DbContextClass(DbContextOptions<DbContextClass> options)
        : base(options)
    {
    }

    public virtual DbSet<UserEntity> User { get; set; }
}
