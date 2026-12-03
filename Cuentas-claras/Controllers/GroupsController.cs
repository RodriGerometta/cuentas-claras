using CuentasClaras.Data;
using CuentasClaras.Models;
using CuentasClaras.Dtos;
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

        [HttpPost("{id}/members")]      // POST /api/groups/1/members
        public async Task<ActionResult> AddMember(int id, [FromBody] AddMemberRequest request)
        {
            // 1. Verificar que el grupo exista
            var group = await _db.Groups.FindAsync(id);
            if (group == null)
            {
                return NotFound(new { message = $"El grupo con ID {id} no existe." });
            }

            // 2. Verificar que el usuario exista en _db.Users
            var user = await _db.Users.FindAsync(request.UserId);
            if (user == null)
            {
                return NotFound(new { message = $"El usuario con ID {request.UserId} no existe." });
            }

            // Extra. Evitar que el usuario se agregue dos veces al mismo grupo
            var alreadyMember = await _db.GroupMembers
                .AnyAsync(gm => gm.GroupId == id && gm.UserId == request.UserId);
            if (alreadyMember)
            {
                return Conflict(new { message = "El usuario ya pertenece a este grupo." });
            }

            // 3. Crear la relación en la tabla intermedia
            var newMember = new GroupMember
            {
                GroupId = id,
                UserId = request.UserId
            };

            // 4. Guardar cambios en la base de datos
            _db.GroupMembers.Add(newMember);
            await _db.SaveChangesAsync();

            return Ok(new { message = "Miembro agregado correctamente." });
        }
    }
}
