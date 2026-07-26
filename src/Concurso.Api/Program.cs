using Concurso.Api.Configurations;
using Concurso.FGV.Data;
using Microsoft.EntityFrameworkCore;

namespace Concurso.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var connectionString = builder.Configuration.GetConnectionString("Default");

            // Add services to the container.
            builder.Services.AddControllers();
            builder.Services.AddRepositorios();
            builder.Services.AddHandlers();
            builder.Services.AddDbContext<ConcursoFGVContext>(options => options.UseNpgsql(connectionString));

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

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
