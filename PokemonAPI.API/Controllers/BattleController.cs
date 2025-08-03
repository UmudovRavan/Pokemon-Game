using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PokemonAPI.Contract.Dtos.Battle;
using PokemonAPI.Contract.Service;

namespace PokemonAPI.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BattleController : ControllerBase
    {
        private readonly IBattleService _battleService;

        public BattleController(IBattleService battleService)
        {
            _battleService = battleService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateBattle([FromBody] BattleRequestDTO battleRequestDto)
        {
            var battle = await _battleService.AddAsync(battleRequestDto);
            return CreatedAtAction(nameof(GetBattleById), new { id = battle.Id }, battle);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBattleById(int id)
        {
            var battle = await _battleService.GetByIdAsync(id);
            if (battle == null)
            {
                return NotFound();
            }
            return Ok(battle);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllBattles()
        {
            var battles = await _battleService.GetAllAsync();
            return Ok(battles);
        }

        [HttpPost("execute")]
        public async Task<IActionResult> ExecuteBattle([FromBody] ExecuteBattleRequestDTO request)
        {
            var result = await _battleService.ExecuteBattleAsync(request.AttackerPokemonId, request.DefenderPokemonId);
            return Ok(new { Message = result });
        }

        [HttpPost("gym")]
        public async Task<IActionResult> ExecuteGymBattle([FromBody] ExecuteGymBattleRequestDTO request)
        {
            var result = await _battleService.ExecuteGymBattleAsync(request.TrainerId, request.TrainerPokemonId, request.GymId);
            return Ok(result);
        }

        [HttpGet("by-trainer/{trainerId}")]
        public async Task<IActionResult> GetByTrainerId(int trainerId)
        {
            var battles = await _battleService.GetByTrainerIdAsync(trainerId);
            if (battles == null)
            {
                return NotFound();
            }
            return Ok(battles);
        }

        [HttpGet("with-trainers/{id}")]
        public async Task<IActionResult> GetWithTrainers(int id)
        {
            var battle = await _battleService.GetWithTrainersAsync(id);
            if (battle == null)
            {
                return NotFound();
            }
            return Ok(battle);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBattle(int id)
        {
            var result = await _battleService.DeleteAsync(id);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }
    }

    public record ExecuteBattleRequestDTO(int AttackerPokemonId, int DefenderPokemonId);
    public record ExecuteGymBattleRequestDTO(int TrainerId, int TrainerPokemonId, int GymId);
}

