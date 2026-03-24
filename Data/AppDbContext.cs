using Microsoft.EntityFrameworkCore;
using MyAwesomeApi.Models.Entities;

namespace MyAwesomeApi.Data
{
	public class AppDbContext : DbContext
	{
		public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

		public DbSet<Product> Products { get; set; } // This becomes the "Products" table
	}
}
