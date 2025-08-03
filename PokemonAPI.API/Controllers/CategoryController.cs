    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using PokemonAPI.Contract.Dtos.Category;
    using PokemonAPI.Contract.Service;

    namespace PokemonAPI.API.Controllers
    {
        [Route("api/[controller]")]
        [ApiController]
        public class CategoryController : ControllerBase
        {
            private readonly ICategoryService _categoryService;
            public CategoryController(ICategoryService categoryService)
            {
                _categoryService = categoryService;
            }
            [HttpPost]
            public async Task<IActionResult> CreateCategory([FromBody] CategoryRequestDTO categoryRequestDto)
            {
                var category = await _categoryService.AddAsync(categoryRequestDto);
                return CreatedAtAction(nameof(GetCategoryById), new { id = category.Id }, category);
            }

            [HttpGet("{id}")]
            public async Task<IActionResult> GetCategoryById(int id)
            {
                var category = await _categoryService.GetByIdAsync(id);
                if (category == null)
                {
                    return NotFound();
                }
                return Ok(category);
            }

            [HttpGet]
            public async Task<IActionResult> GetAllCategories()
            {
                var categories = await _categoryService.GetAllAsync();
                return Ok(categories);
            }

            [HttpGet("with-pokemons")]
            public async Task<IActionResult> GetAllWithPokemons()
            {
                var categories = await _categoryService.GetAllWithPokemonsAsync();
                return Ok(categories);
            }

            [HttpGet("by-name/{name}")]
            public async Task<IActionResult> GetByName(string name)
            {
                var category = await _categoryService.GetByNameAsync(name);
                if (category == null)
                {
                    return NotFound();
                }
                return Ok(category);
            }

            [HttpDelete("{id}")]
            public async Task<IActionResult> DeleteCategory(int id)
            {
                var result = await _categoryService.DeleteAsync(id);
                if (!result)
                {
                    return NotFound();
                }
                return NoContent();
            }
        }
    }
