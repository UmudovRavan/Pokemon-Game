
using Microsoft.Extensions.DependencyInjection;
using PokemonAPI.Domain.Repository;
using PokemonAPI.Persistance.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.Persistance.Extensions
{
    public static class RepositoryExtension
    {
        public static IServiceCollection AddRepositoriesRegistration(this IServiceCollection services)
        {
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            // Trainer repository
            services.AddScoped<ITrainerRepository,TrainerRepository>();
            // Pokemon repository
            services.AddScoped<IPokemonRepository,PokemonRepository>();
            // Ability repository
            services.AddScoped<IAbilityRepository,AbilityRepository>();
            // Battle repository
            services.AddScoped<IBattleRepository, BattleRepository>();
            // Category repository
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            // Badge repository
            services.AddScoped<IBadgeRepository,BadgeRepository>();
            // Gym repository
            services.AddScoped<IGymRepository,GymRepository>();
            // Tournament repository
            services.AddScoped<ITournamentRepository,TournamentRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }
    }
}
