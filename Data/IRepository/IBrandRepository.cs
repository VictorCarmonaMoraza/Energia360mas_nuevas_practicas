using Modelos.Entities;

namespace Data.IRepository
{
    public interface IBrandRepository
    {
        Task<List<Brand>> GetAllBrands();

        Task<Brand> GetBrandById(int id);
    }
}

