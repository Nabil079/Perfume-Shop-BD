using Microsoft.AspNetCore.Mvc;
using PerfumeshopBd.BLL.DTOs;
using PerfumeshopBd.BLL.Services;

namespace PerfumeshopBd.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly ProductService service;

        public ProductController(ProductService service)
        {
            this.service = service;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(service.Get());
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var data = service.Get(id);
            if (data == null) return NotFound();
            return Ok(data);
        }

        [HttpPost]
        public IActionResult Create(ProductDTO product)
        {
            return service.Create(product) ? Ok("Created") : BadRequest();
        }

        [HttpPut]
        public IActionResult Update(ProductDTO product)
        {
            return service.Update(product) ? Ok("Updated") : BadRequest();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            return service.Delete(id) ? Ok("Deleted") : NotFound();
        }
    }
}
