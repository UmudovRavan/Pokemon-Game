using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PokemonAPI.Contract.Dtos.Badge;
using PokemonAPI.Contract.Service;

namespace PokemonAPI.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BadgeController : ControllerBase
    {
        private readonly IBadgeService _badgeService;
        public BadgeController(IBadgeService badgeService)
        {
            _badgeService = badgeService ?? throw new ArgumentNullException(nameof(badgeService));
        }
        [HttpPost]
        public async Task<IActionResult> CreateBadge([FromBody] BadgeRequestDTO badgeRequestDto)
        {
            var badge = await _badgeService.AddAsync(badgeRequestDto);
            return CreatedAtAction(nameof(GetBadgeById), new { id = badge.Id }, badge);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBadgeById(int id)
        {
            var badge = await _badgeService.GetByIdAsync(id);
            if (badge == null)
            {
                return NotFound();
            }
            return Ok(badge);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllBadges()
        {
            var badges = await _badgeService.GetAllAsync();
            return Ok(badges);
        }

        [HttpGet("with-trainer-and-gym/{id}")]
        public async Task<IActionResult> GetWithTrainerAndGym(int id)
        {
            var badge = await _badgeService.GetWithTrainerAndGymAsync(id);
            if (badge == null)
            {
                return NotFound();
            }
            return Ok(badge);
        }

        [HttpGet("for-trainer")]
        public async Task<IActionResult> GetAllForTrainer()
        {
            var badges = await _badgeService.GetAllForTrainerAsync();
            return Ok(badges);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBadge(int id)
        {
            var result = await _badgeService.DeleteAsync(id);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
