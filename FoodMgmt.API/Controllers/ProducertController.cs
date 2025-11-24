using FoodMgmt.Applictiones.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FoodMgmt.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProducertController : ControllerBase
    {
        private readonly IProductsServires _productsServires;
        public ProducertController(IProductsServires productsServires)
        {
            _productsServires=productsServires;
        }

        [HttpGet("GetAllProdertes")]
        public IActionResult GetAll()
        {
            var Result = _productsServires.GetProducts();



            return Ok(Result);


        }
    }
}
