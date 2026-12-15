using AutoRent.Api.Data;
using AutoRent.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoRent.Api.Repositories
{
    public class VoitureRepository : IVoitureRepository
    {
        private readonly ApplicationDbContext _context;

        public VoitureRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Voiture> GetAll()
        {
            // Include() charge la catégorie liée (Eager Loading) : le JSON contiendra l'objet categoryVoiture
            return _context.Voitures
                .Include(v => v.CategoryVoiture)
                .AsNoTracking()
                .OrderBy(v => v.Id)
                .ToList();
        }

        public Voiture? GetById(int id)
        {
            return _context.Voitures
                .Include(v => v.CategoryVoiture)
                .FirstOrDefault(v => v.Id == id);
        }

        public IEnumerable<Voiture> GetByCategoryId(int categoryId)
        {
            return _context.Voitures
                .Where(v => v.CategoryVoitureId == categoryId)
                .Include(v => v.CategoryVoiture)
                .AsNoTracking()
                .OrderBy(v => v.Id)
                .ToList();
        }

        public void Add(Voiture voiture)
        {
            _context.Voitures.Add(voiture);
            _context.SaveChanges();
        }

        public void Update(Voiture voiture)
        {
            _context.Voitures.Update(voiture);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var voiture = _context.Voitures.Find(id);
            if (voiture != null)
            {
                _context.Voitures.Remove(voiture);
                _context.SaveChanges();
            }
        }

        public bool Exists(int id)
        {
            return _context.Voitures.Any(v => v.Id == id);
        }

        public bool MatriculeExists(string matricule, int? excludeId = null)
        {
            return _context.Voitures.Any(v => v.Matricule == matricule && (excludeId == null || v.Id != excludeId));
        }
    }
}
