
using Microsoft.AspNetCore.Mvc;

namespace MiniProductApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetProducts()
        {
            var products = new[]
            {
                new { Id = 1, Name = "Laptop", Price = 120000 },
                new { Id = 2, Name = "Mouse", Price = 1500 },
                new { Id = 3, Name = "Keyboard", Price = 3000 }
            };

            return Ok(products);
        }
    }
}
