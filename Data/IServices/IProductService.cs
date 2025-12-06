using Modelos.Entities;

namespace Data.IServices
{
    public interface IProductService
    {
        Task<List<Product>> GetAllProducts(int id);
        Task<Product> GetProductById(int id);
        
    }
}
