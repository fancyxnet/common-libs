using Microsoft.EntityFrameworkCore;

namespace Cracker.EfCore;

public interface IDbContextOnModelCreating
{
    void OnModelCreating(ModelBuilder modelBuilder);
}
