using Microsoft.AspNetCore.Mvc;
using PokemonAPI.Contract.Dtos.Ability;
using PokemonAPI.Contract.Service;

namespace PokemonAPI.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AbilityController : ControllerBase
    {
        private readonly IAbilityService _abilityService;
        public AbilityController(IAbilityService abilityService)
        {
            _abilityService = abilityService;
        }
        [HttpPost]
        public async Task<IActionResult> CreateAbility([FromBody] AbilityRequestDTO requestDto)
        {
            var ability = await _abilityService.AddAsync(requestDto);
            return CreatedAtAction(nameof(GetAbilityById), new { id = ability.Id }, ability);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAbilityById(int id)
        {
            var ability = await _abilityService.GetByIdAsync(id);
            if (ability == null) return NotFound();
            return Ok(ability);
        }
        [HttpGet]
        public async Task<IActionResult> GetAllAbilities()
        {
            var abilities = await _abilityService.GetAllAsync();
            return Ok(abilities);
        }
        [HttpGet("with-pokemons")]
        public async Task<IActionResult> GetAllWithPokemons()
        {
            var abilities = await _abilityService.GetAllWithPokemonsAsync();
            return Ok(abilities);
        }

        [HttpGet("by-name/{name}")]
        public async Task<IActionResult> GetByName(string name)
        {
            var ability = await _abilityService.GetByNameAsync(name);
            return Ok(ability);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAbility(int id)
        {
            var result = await _abilityService.DeleteAsync(id);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
