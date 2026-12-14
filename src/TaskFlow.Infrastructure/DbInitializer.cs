using Microsoft.AspNetCore.Identity;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Infrastructure;

public class DbInitializer
{

	private readonly AppDbContext _context;
	private readonly IPasswordHasher<UserEntity> _passwordHasher;

	public DbInitializer(AppDbContext context, IPasswordHasher<UserEntity> passwordHasher)
	{
		_context = context;
		_passwordHasher = passwordHasher;
	}

	public async Task SeedUserRolesAsync()
	{
		RoleEntity roleEntity = _context.Set<RoleEntity>().FirstOrDefault();

		if (roleEntity == null)
		{

			Console.WriteLine("======================== Seeding Role =============================");
			roleEntity = new RoleEntity
			{
				Id = Guid.NewGuid(),
				Name = "Admin"
			};

			await _context.Set<RoleEntity>().AddAsync(roleEntity);

			await _context.SaveChangesAsync();

			Console.WriteLine(roleEntity.ToString());
		}
	}

	public async Task SeedAdminUserAsync()
	{
		await SeedUserRolesAsync();

		RoleEntity roleEntity = _context.Set<RoleEntity>().FirstOrDefault();

		var userEntity = _context.Set<UserEntity>().FirstOrDefault();

		Console.WriteLine("======================== Seed Admin =============================");

		if (userEntity == null)
		{
			userEntity = new UserEntity
			{
				Id = Guid.NewGuid(),
				Name = "TestUser",
				Email = "test@example.com",
				CreatedAt = DateTimeOffset.Now,
				UpdatedAt = null,
				Role = roleEntity
			};

			userEntity.Password = _passwordHasher.HashPassword(userEntity, "Test@123");

			await _context.Set<UserEntity>().AddAsync(userEntity);

			await _context.SaveChangesAsync();

			Console.WriteLine(userEntity.ToString());
		}
	}
}
