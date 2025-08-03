using Microsoft.EntityFrameworkCore;
using PokemonAPI.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.Persistance.Data
{
    public class DbContextPokemon : DbContext
    {
        public DbContextPokemon(DbContextOptions<DbContextPokemon> options) : base(options)
        {
        }

        public DbSet<Ability> Abilities { get; set; } 
        public DbSet<Badge> Badges { get; set; } 
        public DbSet<Battle> Battles { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Gym> Gyms { get; set; }
        public DbSet<Pokemon> Pokemons { get; set; }
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<TrainerPokemon> TrainerPokemons { get; set; }
        public DbSet<Tournament> Tournaments { get; set; }
        public DbSet<TournamentParticipant> TournamentParticipants { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Battle>()
                .HasOne(b => b.Attacker)
                .WithMany()
                .HasForeignKey(b => b.AttackerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Battle>()
                .HasOne(b => b.Defender)
                .WithMany()
                .HasForeignKey(b => b.DefenderId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Battle>()
                .HasOne(b => b.Winner)
                .WithMany()
                .HasForeignKey(b => b.WinnerId)
                .OnDelete(DeleteBehavior.Restrict);
        }

    }
}
