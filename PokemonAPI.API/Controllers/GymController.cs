using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PokemonAPI.Contract.Dtos.Gym;
using PokemonAPI.Contract.Service;

namespace PokemonAPI.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GymController : ControllerBase
    {
        private readonly IGymService _gymService;
        public GymController(IGymService gymService)
        {
            _gymService = gymService ?? throw new ArgumentNullException(nameof(gymService));
        }
        [HttpPost]
        public async Task<IActionResult> CreateGym([FromBody] GymRequestDTO gymRequestDto)
        {
            var gym = await _gymService.AddAsync(gymRequestDto);
            return CreatedAtAction(nameof(GetGymById), new { id = gym.Id }, gym);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetGymById(int id)
        {
            var gym = await _gymService.GetByIdAsync(id);
            if (gym == null)
            {
                return NotFound();
            }
            return Ok(gym);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllGyms()
        {
            var gyms = await _gymService.GetAllAsync();
            return Ok(gyms);
        }

        [HttpGet("with-badges")]
        public async Task<IActionResult> GetAllWithBadges()
        {
            var gyms = await _gymService.GetAllWithBadgesAsync();
            return Ok(gyms);
        }

        [HttpGet("by-name/{name}")]
        public async Task<IActionResult> GetByName(string name)
        {
            var gym = await _gymService.GetByNameAsync(name);
            if (gym == null)
            {
                return NotFound();
            }
            return Ok(gym);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGym(int id)
        {
            var result = await _gymService.DeleteAsync(id);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
