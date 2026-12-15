using AutoRent.Api.Models;
using AutoRent.Api.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace AutoRent.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // -> api/voitures
    public class VoituresController : ControllerBase
    {
        private readonly IVoitureRepository _repo;
        private readonly ICategoryVoitureRepository _categoryRepo;

        public VoituresController(IVoitureRepository repo, ICategoryVoitureRepository categoryRepo)
        {
            _repo = repo;
            _categoryRepo = categoryRepo;
        }

        // GET: api/voitures
        [HttpGet]
        public IActionResult GetAll()
        {
            var voitures = _repo.GetAll();
            return Ok(voitures);
        }

        // GET: api/voitures/5
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var voiture = _repo.GetById(id);
            if (voiture == null)
                return NotFound();

            return Ok(voiture);
        }

        // GET: api/voitures/category/2
        [HttpGet("category/{categoryId}")]
        public IActionResult GetByCategory(int categoryId)
        {
            var voitures = _repo.GetByCategoryId(categoryId);
            return Ok(voitures);
        }

        // POST: api/voitures
        [HttpPost]
        public IActionResult Create(Voiture voiture)
        {
            voiture.Id = 0; // identifiant généré par SQL Server

            var erreur = VerifierReglesMetier(voiture);
            if (erreur != null)
                return erreur;

            _repo.Add(voiture);

            // On renvoie la voiture relue en base : elle contient ainsi son objet categoryVoiture
            return CreatedAtAction(nameof(GetById), new { id = voiture.Id }, _repo.GetById(voiture.Id));
        }

        // PUT: api/voitures/5
        [HttpPut("{id}")]
        public IActionResult Update(int id, Voiture voiture)
        {
            if (id != voiture.Id)
                return Problem(statusCode: StatusCodes.Status400BadRequest,
                    detail: "L'id de l'URL doit être identique à l'id du corps de la requête.");

            if (!_repo.Exists(id))
                return NotFound();

            var erreur = VerifierReglesMetier(voiture, excludeId: id);
            if (erreur != null)
                return erreur;

            _repo.Update(voiture);
            return NoContent();
        }

        // DELETE: api/voitures/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (!_repo.Exists(id))
                return NotFound();

            _repo.Delete(id);
            return NoContent();
        }

        /// <summary>
        /// Règles que les attributs de validation ne peuvent pas exprimer : catégorie existante, matricule unique.
        /// Retourne null si tout est valide, sinon une réponse 400 au format « problem details ».
        /// </summary>
        private IActionResult? VerifierReglesMetier(Voiture voiture, int? excludeId = null)
        {
            // Seule la clé étrangère compte : l'objet categoryVoiture éventuellement renvoyé par le client est ignoré
            voiture.CategoryVoiture = null;

            // Matricule normalisé : sans espaces superflus et en majuscules
            voiture.Matricule = (voiture.Matricule ?? string.Empty).Trim().ToUpperInvariant();

            if (!_categoryRepo.Exists(voiture.CategoryVoitureId))
                ModelState.AddModelError(nameof(Voiture.CategoryVoitureId),
                    $"La catégorie {voiture.CategoryVoitureId} n'existe pas.");

            if (voiture.Matricule.Length > 0 && _repo.MatriculeExists(voiture.Matricule, excludeId))
                ModelState.AddModelError(nameof(Voiture.Matricule),
                    "Ce matricule est déjà utilisé par un autre véhicule.");

            return ModelState.IsValid ? null : ValidationProblem(ModelState);
        }
    }
}
