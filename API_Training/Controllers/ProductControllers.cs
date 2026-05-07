using API_Training.Domain.Entities;
using API_Training.Infrastructure.Persintence;
using Microsoft.AspNetCore.Mvc;

namespace MiApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var productos = _context.Productos.ToList();

            return Ok(productos);
        }

        [HttpPost]
        public IActionResult Post(Product producto)
        {
            _context.Productos.Add(producto);
            _context.SaveChanges();

            return Ok(producto);
        }
    }
}