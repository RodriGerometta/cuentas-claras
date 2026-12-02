using CuentasClaras.Data;
using CuentasClaras.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CuentasClaras.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GroupsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public GroupsController(AppDbContext db)
        {
            _db = db;       // ¡EF te lo regala el contenedor!
        }

        [HttpGet]                          // GET /api/groups
        public async Task<ActionResult<List<Group>>> GetAll()
        {
            var groups = await _db.Groups.ToListAsync();
            return Ok(groups);
        }

        [HttpGet("{id}")]                 // GET /api/groups/1
        public async Task<ActionResult<Group>> GetById(int id)
        {
            var group = await _db.Groups.FindAsync(id);
            if (group == null)
            {
                return NotFound();
            }
            return Ok(group);
        }

        [HttpPost]                         // POST /api/groups
        public async Task<ActionResult<Group>> Create(Group group)
        {
            group.CreatedAt = DateTime.UtcNow;

            _db.Groups.Add(group);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = group.Id }, group);
        }
    }
}
