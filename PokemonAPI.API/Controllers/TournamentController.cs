using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PokemonAPI.Contract.Dtos.Gym;
using PokemonAPI.Contract.Dtos.Tournament;
using PokemonAPI.Contract.Service;

namespace PokemonAPI.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TournamentController : ControllerBase
    {
        private readonly ITournamentService _tournamentService;

        public TournamentController(ITournamentService tournamentService)
        {
            _tournamentService = tournamentService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateTournament([FromBody] TournamentRequestDTO tournamentRequestDto)
        {
            var tournament = await _tournamentService.AddAsync(tournamentRequestDto);
            return CreatedAtAction(nameof(GetTournamentById), new { id = tournament.Id }, tournament);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTournamentById(int id)
        {
            var tournament = await _tournamentService.GetByIdAsync(id);
            if (tournament == null)
            {
                return NotFound();
            }
            return Ok(tournament);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTournaments()
        {
            var tournaments = await _tournamentService.GetAllAsync();
            return Ok(tournaments);
        }

        [HttpGet("by-location/{location}")]
        public async Task<IActionResult> GetTournamentsByLocation(string location)
        {
            var tournaments = await _tournamentService.GetTournamentsByLocationAsync(location);
            return Ok(tournaments);
        }

        [HttpGet("upcoming")]
        public async Task<IActionResult> GetUpcomingTournaments()
        {
            var tournaments = await _tournamentService.GetUpcomingTournamentsAsync();
            return Ok(tournaments);
        }

        [HttpGet("eligibility/{trainerId}/{tournamentId}")]
        public async Task<IActionResult> IsTrainerEligibleForTournament(int trainerId, int tournamentId)
        {
            var isEligible = await _tournamentService.IsTrainerEligibleForTournamentAsync(trainerId, tournamentId);
            return Ok(new { IsEligible = isEligible });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTournament(int id)
        {
            var result = await _tournamentService.DeleteAsync(id);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }
        //[HttpGet("{id}")]
        //public async Task<IActionResult> GetGymById(int id)
        //{
        //    // --- TEST MƏQSƏDİ İLƏ SAXTA (DUMMY) DATA ---
        //    // Hələlik databazanız olmadığı üçün, sadəcə sorğunun işlədiyini görmək məqsədilə
        //    // test üçün bir Gym obyekti yaradıb geri qaytarırıq.
        //    var dummyGym = new GymResponseDTO
        //    {
        //        Id = id,
        //        Name = "Viridian City Gym",
        //        Description = "An official Pokémon Gym located in Viridian City.",
        //        LeaderId = 1, // Brock-un ID-si (nümunə)
        //        BadgesNames = new List<string> { "Boulder Badge" }
        //    };
        //    // --- TEST MƏQSƏDİ İLƏ SAXTA (DUMMY) DATA ---

        //    // Həqiqi proyektinizdə bu hissədə databazadan məlumatı almalısınız.
        //    // var realGym = await _gymService.GetByIdAsync(id);
        //    // if (realGym == null) return NotFound();
        //    // return Ok(realGym);

        //    // Gecikməni simulyasiya edək (lazım deyil, ancaq realistik görünür)
        //    await Task.Delay(150);

        //    return Ok(dummyGym); // Test obyektini geri qaytarırıq
        //}
    }
}
