using AutoRent.Api.Data;
using AutoRent.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoRent.Api.Repositories
{
    public class CategoryVoitureRepository : ICategoryVoitureRepository
    {
        private readonly ApplicationDbContext _context;

        public CategoryVoitureRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<CategoryVoiture> GetAll()
        {
            return _context.CategoriesVoitures.AsNoTracking().OrderBy(c => c.Id).ToList();
        }

        public CategoryVoiture? GetById(int id)
        {
            return _context.CategoriesVoitures.AsNoTracking().FirstOrDefault(c => c.Id == id);
        }

        public void Add(CategoryVoiture category)
        {
            _context.CategoriesVoitures.Add(category);
            _context.SaveChanges(); // L'ID auto-incrémenté est généré ici
        }

        public void Update(CategoryVoiture category)
        {
            _context.CategoriesVoitures.Update(category);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var category = _context.CategoriesVoitures.Find(id);
            if (category != null)
            {
                _context.CategoriesVoitures.Remove(category);
                _context.SaveChanges();
            }
        }

        public bool Exists(int id)
        {
            return _context.CategoriesVoitures.Any(c => c.Id == id);
        }
    }
}
