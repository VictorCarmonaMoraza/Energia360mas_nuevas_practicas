using Data.IServices;
using Microsoft.AspNetCore.Mvc;

namespace Energy360_Info.Controllers
{
    [Route("api/brand")]
    [ApiController]
    public class BrandsController : ControllerBase
    {

        private readonly IBrandService _brandService;
        public BrandsController(IBrandService brandService)
        {
            _brandService = brandService;
        }


        [HttpGet("allBrands")]
        public async Task<IActionResult> GetAllProducts()
        {
            try
            {
                var brands = await _brandService.GetAllBrands();
                return Ok(brands);
            }
            catch (Exception)
            {
                return BadRequest("ha surgido un problema");
            }
        }
        [HttpGet("brand/{id}")]
        public async Task<IActionResult> GetTypeProduct(int id)
        {
            try
            {
                var brand = await _brandService.GetBrandById(id);
                return Ok(brand);
            }
            catch (Exception)
            {
                return BadRequest("ha surgido un problema");
            }
        }
    }
}
