using AutoRent.Api.Models;
using AutoRent.Api.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace AutoRent.Api.Controllers
{
    // [ApiController] : validation automatique du JSON reçu (400 si invalide) et liaison du corps de requête
    [ApiController]
    [Route("api/[controller]")] // -> api/categories
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryVoitureRepository _repo;

        public CategoriesController(ICategoryVoitureRepository repo)
        {
            _repo = repo;
        }

        // GET: api/categories
        [HttpGet]
        public IActionResult GetAll()
        {
            var categories = _repo.GetAll();
            return Ok(categories);
        }

        // GET: api/categories/5
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var category = _repo.GetById(id);
            if (category == null)
                return NotFound();

            return Ok(category);
        }

        // POST: api/categories
        [HttpPost]
        public IActionResult Create(CategoryVoiture category)
        {
            category.Id = 0; // l'identifiant est généré par SQL Server : celui du client est ignoré
            _repo.Add(category);
            return CreatedAtAction(nameof(GetById), new { id = category.Id }, category);
        }

        // PUT: api/categories/5
        [HttpPut("{id}")]
        public IActionResult Update(int id, CategoryVoiture category)
        {
            if (id != category.Id)
                return Problem(statusCode: StatusCodes.Status400BadRequest,
                    detail: "L'id de l'URL doit être identique à l'id du corps de la requête.");

            if (!_repo.Exists(id))
                return NotFound();

            _repo.Update(category);
            return NoContent();
        }

        // DELETE: api/categories/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (!_repo.Exists(id))
                return NotFound();

            _repo.Delete(id);
            return NoContent();
        }
    }
}
