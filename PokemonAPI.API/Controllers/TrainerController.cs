using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PokemonAPI.Contract.Dtos.Trainer;
using PokemonAPI.Contract.Service;

namespace PokemonAPI.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TrainerController : ControllerBase
    {
        private readonly ITrainerService _trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateTrainer([FromBody] TrainerRequestDTO trainerRequestDto)
        {
            var trainer = await _trainerService.AddAsync(trainerRequestDto);
            return CreatedAtAction(nameof(GetTrainerById), new { id = trainer.Id }, trainer);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTrainerById(int id)
        {
            var trainer = await _trainerService.GetByIdAsync(id);
            if (trainer == null)
            {
                return NotFound();
            }
            return Ok(trainer);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTrainers()
        {
            var trainers = await _trainerService.GetAllAsync();
            return Ok(trainers);
        }

        [HttpGet("with-badges")]
        public async Task<IActionResult> GetTrainersWithBadges()
        {
            var trainers = await _trainerService.GetTrainersWithBadgesAsync();
            return Ok(trainers);
        }

        [HttpGet("with-pokemons/{trainerId}")]
        public async Task<IActionResult> GetTrainerWithPokemons(int trainerId)
        {
            var trainer = await _trainerService.GetTrainerWithPokemonsAsync(trainerId);
            if (trainer == null)
            {
                return NotFound();
            }
            return Ok(trainer);
        }

        [HttpGet("check-email/{email}")]
        public async Task<IActionResult> IsEmailUnique(string email)
        {
            var isUnique = await _trainerService.IsEmailUniqueAsync(email);
            return Ok(new { IsUnique = isUnique });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTrainer(int id)
        {
            var result = await _trainerService.DeleteAsync(id);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }
        [HttpPost("register-with-starter")]
        public async Task<IActionResult> RegisterWithStarter([FromBody] TrainerRegisterWithStarterDTO dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.StarterType))
            {
                return BadRequest("Name and starter type are required.");
            }

            var newTrainer = await _trainerService.RegisterWithStarterAsync(dto);
            return CreatedAtAction(nameof(GetTrainerById), new { id = newTrainer.Id }, newTrainer);
        }
    }
}
