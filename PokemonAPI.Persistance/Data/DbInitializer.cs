using PokemonAPI.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.Persistance.Data
{
    public static class DbInitializer
    {
        public static void Initialize(DbContextPokemon context)
        {
            // Verilənlər bazasının mövcud olduğundan əmin olun
            context.Database.EnsureCreated();

            // Əgər Categories cədvəlində heç bir məlumat yoxdursa, başlanğıc kateqoriyaları əlavə et
            if (context.Categories.Any())
            {
                return; // Baza artıq məlumatlarla doldurulub, heç nə etmə
            }

            var categories = new Category[]
            {
                new Category{Name="Fire", Description="Fire type Pokémon"},
                new Category{Name="Water", Description="Water type Pokémon"},
                new Category{Name="Grass", Description="Grass type Pokémon"},
                // Gələcəkdə digər növləri də əlavə edə bilərsiniz
                new Category{Name="Electric", Description="Electric type Pokémon"},
                new Category{Name="Psychic", Description="Psychic type Pokémon"},
                new Category{Name="Normal", Description="Normal type Pokémon"}
            };

            foreach (Category c in categories)
            {
                context.Categories.Add(c);
            }
            context.SaveChanges();
        }
    }
}
