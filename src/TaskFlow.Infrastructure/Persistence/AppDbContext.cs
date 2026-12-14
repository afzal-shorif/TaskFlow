using Microsoft.EntityFrameworkCore;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Infrastructure;

public class AppDbContext : DbContext
{

	public AppDbContext(DbContextOptions<AppDbContext> options)
		: base(options)
	{
	}

	protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
	{
		optionsBuilder.UseInMemoryDatabase("MyDatabase");
		base.OnConfiguring(optionsBuilder);
	}

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		var adminRoleId = Guid.NewGuid();

		base.OnModelCreating(modelBuilder);
	}

	public DbSet<TaskEntity> Tasks { get; set; }
	public DbSet<UserEntity> Users { get; set; }
	public DbSet<RoleEntity> Roles { get; set; }

}
