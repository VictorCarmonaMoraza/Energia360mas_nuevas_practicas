using Data.IRepository;
using Data.IServices;
using Modelos.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Services
{
    public class BrandAccessService: IBrandAccessService
    {
        private readonly IBrandAccessRepository _brandAccessRepository;
        public BrandAccessService(IBrandAccessRepository brandAccessRepository)
        {
            _brandAccessRepository = brandAccessRepository;
        }
        public Task<List<BrandServiceAccess>> GetAllBrandsAccess()
        {
            return _brandAccessRepository.GetAllBrandAccess();
        }

        public Task<BrandServiceAccess> GetBrandAccessById(int id)
        {
            return _brandAccessRepository.GetBrandAccessById(id);
        }
    }
}
