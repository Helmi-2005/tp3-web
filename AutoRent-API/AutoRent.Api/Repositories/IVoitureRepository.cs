using AutoRent.Api.Models;

namespace AutoRent.Api.Repositories
{
    public interface IVoitureRepository
    {
        IEnumerable<Voiture> GetAll();
        Voiture? GetById(int id);
        IEnumerable<Voiture> GetByCategoryId(int categoryId);
        void Add(Voiture voiture);
        void Update(Voiture voiture);
        void Delete(int id);
        bool Exists(int id);

        /// <summary>Indique si un matricule est déjà utilisé (excludeId : ignore le véhicule en cours de modification).</summary>
        bool MatriculeExists(string matricule, int? excludeId = null);
    }
}
