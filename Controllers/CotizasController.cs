using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Web.Api.Data;
using Web.Api.Models;

namespace Web.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CotizasController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CotizasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Cotiza
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cotiza>>> GetCotiza()
        {
            return await _context.Cotizas.ToListAsync();
        }

        // GET: api/Cotiza/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Cotiza>> GetCotiza(int id)
        {
            var cotiza = await _context.Cotizas.FindAsync(id);

            if (cotiza == null)
            {
                return NotFound();
            }

            return cotiza;
        }

        // POST: api/Cotiza
        [HttpPost]
        public async Task<ActionResult<Cotiza>> PostCotiza(Cotiza cotiza)
        {
            _context.Cotizas.Add(cotiza);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetCotiza", new { id = cotiza.Id }, cotiza);
        }

        // PUT: api/Cotiza/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCotiza(int id, Cotiza cotiza)
        {
            if (id != cotiza.Id)
            {
                return BadRequest();
            }

            _context.Entry(cotiza).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CotizaExists(id))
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

        // DELETE: api/Cotiza/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCotiza(int id)
        {
            var cotiza = await _context.Cotizas.FindAsync(id);
            if (cotiza == null)
            {
                return NotFound();
            }

            _context.Cotizas.Remove(cotiza);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CotizaExists(int id)
        {
            return _context.Cotizas.Any(e => e.Id == id);
        }
    }
}
