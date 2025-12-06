
using Modelos.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.IServices
{
    public interface IBrandAccessService
    {
        Task<List<BrandServiceAccess>> GetAllBrandsAccess();
        Task<BrandServiceAccess> GetBrandAccessById(int id);
    }
}
