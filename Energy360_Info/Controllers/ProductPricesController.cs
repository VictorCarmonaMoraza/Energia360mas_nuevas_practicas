using Microsoft.AspNetCore.Mvc;

namespace Energy360_Info.Controllers
{
    public class ProductPricesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
