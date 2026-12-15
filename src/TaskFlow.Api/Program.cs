using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

using MediatR;

using TaskFlow.Application;
using TaskFlow.Application.Commands;
using TaskFlow.Application.Behavior;
using TaskFlow.Infrastructure;
using TaskFlow.Model;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
//builder.Services.AddOpenApi();
builder.Services.AddMediatR(options =>
{
	options.LicenseKey = "";
	options.RegisterServicesFromAssembly(typeof(CreateTaskCommand).Assembly);
	options.AddBehavior<
		IPipelineBehavior<UpdateTaskCommand, TaskDto>,
		UpdateTaskValidateBehavior
	>();
});

builder.Services.AddHttpContextAccessor();

builder.Services.AddApplicationDependcency();

builder.Services.AddInfrastructureDependency();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
	options.TokenValidationParameters = new TokenValidationParameters
	{
		ValidateIssuer = true,
		ValidateAudience = true,
		ValidateLifetime = true,
		ValidateIssuerSigningKey = true,
		ValidIssuer = builder.Configuration["Jwt:Issuer"],
		ValidAudiences = [builder.Configuration["Jwt:Audience"]],
		IssuerSigningKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
	};
});

builder.Services.AddSwaggerGen(options =>
{
	options.SwaggerDoc("v1", new OpenApiInfo
	{
		Title = "TaskFlow API",
		Version = "v1"
	});

	options.AddSecurityDefinition("bearer", new OpenApiSecurityScheme
	{
		Type = SecuritySchemeType.Http,
		Scheme = "bearer",
		BearerFormat = "jwt",
		Description = "JWT Authentication header"
	});

	options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
	{
		[new OpenApiSecuritySchemeReference("bearer", document)] = []
	});
});


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI(options =>
	{
		options.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
		options.RoutePrefix = "";
	});

	app.MapOpenApi();
}

app.MapControllers();
app.UseAuthentication();
app.UseAuthorization();

using (var scope = app.Services.CreateScope())
{
	var dbInitializer = scope.ServiceProvider.GetRequiredService<DbInitializer>();

	dbInitializer.SeedAdminUserAsync();

	// TODO: For dev environment, we will seed some fake data here
}

app.Run();
