using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MyAwesomeApi.Data;
using MyAwesomeApi.Services;
using System.Text;
//using static MyAwesomeApi.Services.SystemStatusService;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//builder.Services.AddScoped<ISystemStatusService, SystemStatusService>();

builder.Services.AddDbContext<AppDbContext>(options =>
	options.UseSqlite("Data Source=app.db")); // Creates a local file called app.db
builder.Services.AddAutoMapper(typeof(MappingProfile));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
	.AddJwtBearer(options => {
		options.TokenValidationParameters = new TokenValidationParameters
		{
			ValidateIssuer = true,
			ValidateAudience = true,
			ValidateLifetime = true,
			ValidateIssuerSigningKey = true,
			ValidIssuer = builder.Configuration["Jwt:Issuer"],
			ValidAudience = builder.Configuration["Jwt:Audience"],
			IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
		};
	});

builder.Services.AddScoped<ITokenService, TokenService>();

builder.Services.AddAuthorization();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ExceptionMiddleware>();

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

/// Custom middleware
//app.Use(async (context, next) =>
//{
//	// 1. Try to get the value from the header
//	if (context.Request.Headers.TryGetValue("X-Secret-Key", out var extractedKey))
//	{
//		// 2. Check if the value matches your password
//		if (extractedKey == "MyPassword")
//		{
//			// 3. Success! Move to the next middleware (or Controller)
//			await next();
//			return;
//		}
//	}

//	// 4. If we reach here, the key was missing or wrong
//	context.Response.StatusCode = 401;
//	await context.Response.WriteAsync("Invalid or missing Secret Key.");
//});

app.Run();
