
using Microsoft.EntityFrameworkCore;
using PokemonAPI.API.Profiles;
using PokemonAPI.Application.Extensions;
using PokemonAPI.Persistance.Data;
using PokemonAPI.Persistance.Extensions;
using Serilog;

namespace PokemonAPI.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddAutoMapper(opt =>
           {
               opt.AddProfile(new CustomProfile());
           });
            builder.Host.UseSerilog((context, configuration) =>
    configuration.ReadFrom.Configuration(context.Configuration));


            builder.Services.AddDbContext<DbContextPokemon>(options =>
               options.UseSqlServer(builder.Configuration.GetConnectionString("APIPokemon")));

            builder.Services.AddRepositoriesRegistration();
            builder.Services.AddServiceRegistration();

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                try
                {
                    var context = services.GetRequiredService<DbContextPokemon>();
                    DbInitializer.Initialize(context);
                }
                catch (Exception ex)
                {
                    var logger = services.GetRequiredService<ILogger<Program>>();
                    logger.LogError(ex, "An error occurred while seeding the database.");
                }

                // Configure the HTTP request pipeline.
                if (app.Environment.IsDevelopment())
                {
                    app.UseSwagger();
                    app.UseSwaggerUI();
                }

                app.UseHttpsRedirection();

                app.UseAuthorization();


                app.MapControllers();

                app.Run();
            }
        }
    }
}