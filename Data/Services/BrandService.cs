using Data.IRepository;
using Data.IServices;
using Modelos.Entities;

namespace Data.Services
{
    public class BrandService : IBrandService
    {

        private readonly IBrandRepository _brandRepository;
        public BrandService(IBrandRepository brandRepository)
        {
            _brandRepository = brandRepository;
        }
        public Task<List<Brand>> GetAllBrands()
        {
            return _brandRepository.GetAllBrands();
        }

        public Task<Brand> GetBrandById(int id)
        {
            return _brandRepository.GetBrandById(id);
        }
    }
}
