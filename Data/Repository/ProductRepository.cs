using Data.DbContext_Conection;
using Data.IRepository;
using Microsoft.EntityFrameworkCore;
using Modelos.Entities;

namespace Data.Repository
{
    public class ProductRepository : IProductRepository
    {

        private readonly ApplicationDbContext _context;

        public ProductRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Product>> GetAllProducts()
        {
            return await _context.Products
                .Include(p => p.Prices)
                .Include(p => p.Locations)
                .Include(p => p.Details)
                .ToListAsync();
        }

        public async Task<Product> GetProductById(int id)
        {
            return await _context.Products
                 .Include(p => p.Prices)
                 .Include(p => p.Locations)
                 .Include(p => p.Details)
                 .FirstOrDefaultAsync(p => p.ProductID == id);
        }
    }
}
