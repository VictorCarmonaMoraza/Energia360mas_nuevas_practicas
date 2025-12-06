using Data.IServices;
using Microsoft.AspNetCore.Mvc;

namespace Energy360_Info.Controllers
{
    [Route("api/brandService")]
    [ApiController]
    public class BrandServiceAccessController : ControllerBase
    {
        private readonly IBrandAccessService _brandAccessService;
        public BrandServiceAccessController(IBrandAccessService brandAccessService)
        {
            _brandAccessService = brandAccessService;
        }


        [HttpGet("allBrandServices")]
        public async Task<IActionResult> GetAllProducts()
        {
            try
            {
                var brands = await _brandAccessService.GetAllBrandsAccess();
                return Ok(brands);
            }
            catch (Exception)
            {
                return BadRequest("ha surgido un problema");
            }
        }
        [HttpGet("brandService/{id}")]
        public async Task<IActionResult> GetTypeProduct(int id)
        {
            try
            {
                var brand = await _brandAccessService.GetBrandAccessById(id);
                return Ok(brand);
            }
            catch (Exception)
            {
                return BadRequest("ha surgido un problema");
            }
        }
    }
}
