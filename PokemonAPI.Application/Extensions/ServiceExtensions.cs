using Microsoft.Extensions.DependencyInjection;
using PokemonAPI.Application.Service;
using PokemonAPI.Contract.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.Application.Extensions
{
    public static class ServiceExtensions
    {
        public static IServiceCollection AddServiceRegistration(this IServiceCollection services)
        {
            services.AddScoped(typeof(GenericService<,,>), typeof(GenericService<,,>));
            services.AddScoped<IAbilityService, AbilityService>();
            services.AddScoped<IPokemonService, PokemonService>();
            services.AddScoped<IBadgeService, BadgeService>();
            services.AddScoped<IBattleService, BattleService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IGymService, GymService>();
            services.AddScoped<ITournamentService, TournamentService>();
            services.AddScoped<ITrainerService, TrainerService>();
            return services;
        }
    }
}
