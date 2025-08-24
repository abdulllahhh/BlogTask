
using Application.UseCases.AuthorUseCase;
using Domain.Interfaces;
using Infrastructure.Persistence;
using Infrastructure.Repositoties;
using Microsoft.EntityFrameworkCore;
namespace BlogTask
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
            var connectionString =
                    builder.Configuration.GetConnectionString("DefaultConnection")
                        ?? throw new InvalidOperationException("Connection string"
                        + "'DefaultConnection' not found.");

            builder.Services.AddScoped<IAuthorRepository, EfAuthorRepository>();

            builder.Services.AddScoped<CreateAuthorHandler>();
            builder.Services.AddScoped<GetAuthorByIdHandler>();
            builder.Services.AddScoped<UpdateAuthorHandler>();
            builder.Services.AddScoped<DeleteAuthorHandler>();

            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
