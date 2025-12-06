using Data.IServices;
using Data.Services;
using Microsoft.AspNetCore.Mvc;
using Modelos.DTOs;
using Modelos.Entities;
using System.Security.Cryptography;
using System.Text;

namespace Energy360_Info.Controllers
{
    [Route("api/product")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;
        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }


        //Obtener todos los usuarios
        [HttpGet("allProducts")]
        public async Task<IActionResult> GetAllProducts()
        {
            try
            {
                // 1. Obtener BrandId desde el middleware
                var brandId = HttpContext.Items["BrandId"] as int?;

                if (brandId == null)
                    return BadRequest("Debe enviar el encabezado X-Brand-Id.");

                // 2. Pasar BrandId al servicio
                var products = await _productService.GetAllProducts(brandId.Value);

                return Ok(products);
            }
            catch (Exception)
            {
                return BadRequest("ha surgido un problema");
            }
        }
        [HttpGet("product/{id}")]
        public async Task<IActionResult> GetTypeProduct(int id)
        {
            try
            {
                var product = await _productService.GetProductById(id);
                var productActual = rellenarProducto(product, id);
                return Ok(productActual);
            }
            catch (Exception)
            {
                return BadRequest("ha surgido un problema");
            }

        }

        private  Product rellenarProducto(Product product, int id)
        {
            var productActual = new Product();
            if (id == 2)
            {
                productActual = new Product
                {
                    ProductID = product.ProductID,
                    ProductName = product.ProductName,
                    ProductType = product.ProductType,
                    CreatedAt = product.CreatedAt,
                    Prices = product.Prices,
                    Locations = product.Locations,
                    Details = []
                };
                return productActual;
            }
            else if (id == 3)
            {
                productActual = new Product
                {
                    ProductID = product.ProductID,
                    ProductName = product.ProductName,
                    ProductType = product.ProductType,
                    CreatedAt = product.CreatedAt,
                    Prices = product.Prices,
                    Locations = [],
                    Details = product.Details
                };
                return productActual;
            }
            else
            {
                productActual = new Product
                {
                    ProductID = product.ProductID,
                    ProductName = product.ProductName,
                    ProductType = product.ProductType,
                    CreatedAt = product.CreatedAt,
                    Prices = product.Prices,
                    Locations = product.Locations,
                    Details = product.Details
                };
                return productActual;
            }
        }
    }
}
