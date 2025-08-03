using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PokemonAPI.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class FactoringEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Pokemons_Abilities_AbilityId",
                table: "Pokemons");

            migrationBuilder.DropIndex(
                name: "IX_Pokemons_AbilityId",
                table: "Pokemons");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "Trainers");

            migrationBuilder.DropColumn(
                name: "Experience",
                table: "Trainers");

            migrationBuilder.DropColumn(
                name: "Fame",
                table: "Trainers");

            migrationBuilder.DropColumn(
                name: "Gold",
                table: "Trainers");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "TrainerPokemons");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "Tournaments");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "TournamentParticipants");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "Pokemons");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "Gyms");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "Battles");

            migrationBuilder.DropColumn(
                name: "ResultSummary",
                table: "Battles");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "Badges");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "Abilities");

            migrationBuilder.RenameColumn(
                name: "IsStarter",
                table: "TrainerPokemons",
                newName: "IsFainted");

            migrationBuilder.RenameColumn(
                name: "CurrentHP",
                table: "TrainerPokemons",
                newName: "Level");

            migrationBuilder.RenameColumn(
                name: "RoundReached",
                table: "TournamentParticipants",
                newName: "Score");

            migrationBuilder.RenameColumn(
                name: "IsLegendary",
                table: "Pokemons",
                newName: "IsDeleted");

            migrationBuilder.RenameColumn(
                name: "AbilityId",
                table: "Pokemons",
                newName: "Experience");

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Trainers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Trainers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "CaughtDate",
                table: "TrainerPokemons",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "TrainerPokemons",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Tournaments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "TournamentParticipants",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "EvolutionLevel",
                table: "Pokemons",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "EvolvesToId",
                table: "Pokemons",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImagePath",
                table: "Pokemons",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Gyms",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Categories",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Battles",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "Result",
                table: "Battles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Badges",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Abilities",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "AbilityPokemon",
                columns: table => new
                {
                    AbilitiesId = table.Column<int>(type: "int", nullable: false),
                    PokemonsId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AbilityPokemon", x => new { x.AbilitiesId, x.PokemonsId });
                    table.ForeignKey(
                        name: "FK_AbilityPokemon_Abilities_AbilitiesId",
                        column: x => x.AbilitiesId,
                        principalTable: "Abilities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AbilityPokemon_Pokemons_PokemonsId",
                        column: x => x.PokemonsId,
                        principalTable: "Pokemons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Pokemons_EvolvesToId",
                table: "Pokemons",
                column: "EvolvesToId");

            migrationBuilder.CreateIndex(
                name: "IX_AbilityPokemon_PokemonsId",
                table: "AbilityPokemon",
                column: "PokemonsId");

            migrationBuilder.AddForeignKey(
                name: "FK_Pokemons_Pokemons_EvolvesToId",
                table: "Pokemons",
                column: "EvolvesToId",
                principalTable: "Pokemons",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Pokemons_Pokemons_EvolvesToId",
                table: "Pokemons");

            migrationBuilder.DropTable(
                name: "AbilityPokemon");

            migrationBuilder.DropIndex(
                name: "IX_Pokemons_EvolvesToId",
                table: "Pokemons");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "Trainers");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Trainers");

            migrationBuilder.DropColumn(
                name: "CaughtDate",
                table: "TrainerPokemons");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "TrainerPokemons");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Tournaments");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "TournamentParticipants");

            migrationBuilder.DropColumn(
                name: "EvolutionLevel",
                table: "Pokemons");

            migrationBuilder.DropColumn(
                name: "EvolvesToId",
                table: "Pokemons");

            migrationBuilder.DropColumn(
                name: "ImagePath",
                table: "Pokemons");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Gyms");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Battles");

            migrationBuilder.DropColumn(
                name: "Result",
                table: "Battles");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Badges");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Abilities");

            migrationBuilder.RenameColumn(
                name: "Level",
                table: "TrainerPokemons",
                newName: "CurrentHP");

            migrationBuilder.RenameColumn(
                name: "IsFainted",
                table: "TrainerPokemons",
                newName: "IsStarter");

            migrationBuilder.RenameColumn(
                name: "Score",
                table: "TournamentParticipants",
                newName: "RoundReached");

            migrationBuilder.RenameColumn(
                name: "IsDeleted",
                table: "Pokemons",
                newName: "IsLegendary");

            migrationBuilder.RenameColumn(
                name: "Experience",
                table: "Pokemons",
                newName: "AbilityId");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "Trainers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Experience",
                table: "Trainers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Fame",
                table: "Trainers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Gold",
                table: "Trainers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "TrainerPokemons",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "Tournaments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "TournamentParticipants",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "Pokemons",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "Gyms",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "Categories",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "Battles",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ResultSummary",
                table: "Battles",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "Badges",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "Abilities",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Pokemons_AbilityId",
                table: "Pokemons",
                column: "AbilityId");

            migrationBuilder.AddForeignKey(
                name: "FK_Pokemons_Abilities_AbilityId",
                table: "Pokemons",
                column: "AbilityId",
                principalTable: "Abilities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
