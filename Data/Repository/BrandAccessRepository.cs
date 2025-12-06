using Data.DbContext_Conection;
using Data.IRepository;
using Microsoft.EntityFrameworkCore;
using Modelos.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Repository
{
    public class BrandAccessRepository : IBrandAccessRepository
    {
        private readonly ApplicationDbContext _context;

        public BrandAccessRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<BrandServiceAccess>> GetAllBrandAccess()
        {
            return await _context.BrandServiceAccess.ToListAsync();
        }

        public async Task<BrandServiceAccess> GetBrandAccessById(int id)
        {
            return await _context.BrandServiceAccess.FindAsync(id);
        }

        public async Task<bool> IsServiceEnabled(int brandId, string serviceName)
        {
            var access = await _context.BrandServiceAccess
                .Where(x => x.BrandID == brandId && x.ServiceName == serviceName)
                .FirstOrDefaultAsync();

            if (access == null)
                return false;

            return access.IsEnabled;
        }

    }
}
