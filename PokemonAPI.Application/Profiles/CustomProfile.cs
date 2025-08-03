using AutoMapper;
using PokemonAPI.Contract.Dtos.Ability;
using PokemonAPI.Contract.Dtos.Badge;
using PokemonAPI.Contract.Dtos.Battle;
using PokemonAPI.Contract.Dtos.Category;
using PokemonAPI.Contract.Dtos.Gym;
using PokemonAPI.Contract.Dtos.Pokemon;
using PokemonAPI.Contract.Dtos.Tournament;
using PokemonAPI.Contract.Dtos.Trainer;
using PokemonAPI.Domain.Entity;

namespace PokemonAPI.API.Profiles
{
    public class CustomProfile : Profile
    {
        public CustomProfile()
        {
            CreateMap<Ability,AbilityRequestDTO>().ReverseMap();
            CreateMap<Ability, AbilityResponseDTO>().ReverseMap();
            CreateMap<Badge, BadgeRequestDTO>().ReverseMap();
            CreateMap<Badge, BadgeResponseDTO>().ReverseMap();
            CreateMap<Battle, BattleRequestDTO>().ReverseMap();
            CreateMap<Battle, BattleResponseDTO>().ReverseMap();
            CreateMap<Battle,GymBattleResultDTO>().ReverseMap();
            CreateMap<Category, CategoryRequestDTO>().ReverseMap();
            CreateMap<Category, CategoryResponseDTO>().ReverseMap();
            CreateMap<Gym, GymRequestDTO>().ReverseMap();
            CreateMap<Gym, GymResponseDTO>().ReverseMap();
            CreateMap<Pokemon, PokemonRequestDTO>().ReverseMap();
            CreateMap<Pokemon,PokemonResponseDTO>().ReverseMap();
            CreateMap<Tournament, TournamentRequestDTO>().ReverseMap();
            CreateMap<Tournament, TournamentResponseDTO>().ReverseMap();
            CreateMap<Trainer, TrainerRequestDTO>().ReverseMap();
            CreateMap<Trainer, TrainerResponseDTO>().ReverseMap();
        }
    }

}
