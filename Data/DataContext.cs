using Microsoft.EntityFrameworkCore;
using WebApiDocker.Models;

namespace WebApiDocker.Data;

public class DataContext(DbContextOptions<DataContext> dbContext) : DbContext(dbContext)
{
	public DbSet<JunkFood> JunkFoods { get; set; }
}
