using Microsoft.AspNetCore.Mvc;
using Fracto.Data;

namespace Fracto.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SpecializationsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public SpecializationsController(ApplicationDbContext context) => _context = context;

        [HttpGet]
        public IActionResult GetAll()
        {
            var list = _context.Specializations
                .Select(s => new { s.SpecializationId, s.SpecializationName })
                .ToList();
            return Ok(list);
        }
    }
}
