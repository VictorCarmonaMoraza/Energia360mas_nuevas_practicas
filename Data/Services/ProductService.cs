using Data.IRepository;
using Data.IServices;
using Data.Repository;
using Modelos.Entities;

namespace Data.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly IBrandAccessRepository _brandAccessRepository;
        public ProductService(IProductRepository productRepository, IBrandAccessRepository brandAccessRepository)
        {
            _productRepository = productRepository;
            _brandAccessRepository = brandAccessRepository;

        }

        // Obtener todos los productos filtrados según permisos de la marca
        public async Task<List<Product>> GetAllProducts(int brandId)
        {
            // 1. Consultar permisos de la marca
            bool canSeePrices = await _brandAccessRepository.IsServiceEnabled(brandId, "Prices");
            bool canSeeLocations = await _brandAccessRepository.IsServiceEnabled(brandId, "Locations");
            bool canSeeDetails = await _brandAccessRepository.IsServiceEnabled(brandId, "Details");

            // 2. Obtener productos desde el repositorio
            var products = await _productRepository.GetAllProducts();

            // 3. Filtrar la información según los permisos
            foreach (var product in products)
            {
                if (!canSeePrices)
                    product.Prices = null;

                if (!canSeeLocations)
                    product.Locations = null;

                if (!canSeeDetails)
                    product.Details = null;
            }

            return products;
        }

        async Task<Product> IProductService.GetProductById(int id)
        {
            return await _productRepository.GetProductById(id);
        }
    }
    
}
