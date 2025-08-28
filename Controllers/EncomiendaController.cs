using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Web.Api.Data;
using Web.Api.Models;

namespace Web.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EncomiendaController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public EncomiendaController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Encomienda
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Encomienda>>> GetEncomiendas()
        {
            return await _context.Encomiendas.ToListAsync();
        }

        // GET: api/Encomienda/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Encomienda>> GetEncomienda(int id)
        {
            var encomienda = await _context.Encomiendas.FindAsync(id);

            if (encomienda == null)
            {
                return NotFound();
            }

            return encomienda;
        }

        // POST: api/Encomienda
        [HttpPost]
        public async Task<ActionResult<Encomienda>> PostEncomienda(Encomienda encomienda)
        {
            _context.Encomiendas.Add(encomienda);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetEncomienda", new { id = encomienda.IdEncomienda }, encomienda);
        }

        // PUT: api/Encomienda/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEncomienda(int id, Encomienda encomienda)
        {
            if (id != encomienda.IdEncomienda)
            {
                return BadRequest();
            }

            _context.Entry(encomienda).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EncomiendaExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/Encomienda/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEncomienda(int id)
        {
            var encomienda = await _context.Encomiendas.FindAsync(id);
            if (encomienda == null)
            {
                return NotFound();
            }

            _context.Encomiendas.Remove(encomienda);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool EncomiendaExists(int id)
        {
            return _context.Encomiendas.Any(e => e.IdEncomienda == id);
        }
    }
}
