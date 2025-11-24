using FoodMgmt.Applictiones.Interface;
using FoodMgmt.Domin.Entity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FoodMgmt.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BrandController : ControllerBase
    {
        private IBrandServires _brandServires;
        public BrandController(IBrandServires brandServires)
        {
            _brandServires = brandServires;

        }
        [HttpGet("GetAllBrands")]

        public IActionResult Get()
        {
            var model = _brandServires.GetBrand();
            return Ok(model);
        }
        [HttpGet("GetById/{brandid}")]
        public IActionResult GetBYId(long brandid)
        {
            return Ok(_brandServires.GetById(brandid));
        }

        [HttpPut("Update")]
        
        
        public IActionResult Update(Brand brand)
        {
            return Ok(_brandServires.Update(brand));

        }

}

    }

