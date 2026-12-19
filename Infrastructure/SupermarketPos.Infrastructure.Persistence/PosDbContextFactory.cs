using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace SupermarketPos.Infrastructure.Persistence;

public sealed class PosDbContextFactory : IDesignTimeDbContextFactory<PosDbContext>
{
	public PosDbContext CreateDbContext(string[] args)
	{
		return new PosDbContext(new DbContextOptionsBuilder<PosDbContext>().UseSqlite("Data Source=pos-design.db").Options);
	}
}
