using Microsoft.AspNetCore.Mvc;
using PerfumeshopBd.BLL.DTOs;
using PerfumeshopBd.BLL.Services;

namespace PerfumeshopBd.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly UserService service;

        public UserController(UserService service)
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
        public IActionResult Create(UserDTO user)
        {
            return service.Create(user) ? Ok("User Created") : BadRequest();
        }

        [HttpPut]
        public IActionResult Update(UserDTO user)
        {
            return service.Update(user) ? Ok("User Updated") : BadRequest();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            return service.Delete(id) ? Ok("User Deleted") : NotFound();
        }
    }
}
