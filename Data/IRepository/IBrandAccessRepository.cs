using Modelos.Entities;

namespace Data.IRepository
{
    public interface IBrandAccessRepository
    {
        Task<List<BrandServiceAccess>> GetAllBrandAccess();

        Task<BrandServiceAccess> GetBrandAccessById(int id);

        Task<bool> IsServiceEnabled(int brandId, string serviceName);
    }
}

