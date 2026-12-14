using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Infrastructure;

public static class DbServiceConfiguration
{
	public static IServiceCollection AddInfrastructureDependency(this IServiceCollection service)
	{
		service.AddDbContext<AppDbContext>(options => { });
		service.AddScoped<DbInitializer>();

		return service;
	}
}
