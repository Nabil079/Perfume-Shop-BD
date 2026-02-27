using Microsoft.AspNetCore.Mvc;
using PerfumeshopBd.BLL.DTOs;
using PerfumeshopBd.BLL.Services;

namespace PerfumeshopBd.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly OrderService service;

        public OrderController(OrderService service)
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
        public IActionResult Create(OrderDTO order)
        {
            return service.Create(order) ? Ok("Order Created") : BadRequest();
        }

        [HttpPut]
        public IActionResult Update(OrderDTO order)
        {
            return service.Update(order) ? Ok("Order Updated") : BadRequest();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            return service.Delete(id) ? Ok("Order Deleted") : NotFound();
        }
    }
}
