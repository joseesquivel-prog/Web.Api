using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Web.Api.Data;
using Web.Api.Models;

namespace Web.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactarsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ContactarsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Contactars
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Contactar>>> GetContactars()
        {
            return await _context.Contactars.ToListAsync();
        }

        // GET: api/Contactars/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Contactar>> GetContactar(int id)
        {
            var contactar = await _context.Contactars.FindAsync(id);

            if (contactar == null)
            {
                return NotFound();
            }

            return contactar;
        }

        // PUT: api/Contactars/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutContactar(int id, Contactar contactar)
        {
            if (id != contactar.idContactar)
            {
                return BadRequest();
            }

            _context.Entry(contactar).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ContactarExists(id))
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

        // POST: api/Contactars
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Contactar>> PostContactar(Contactar contactar)
        {
            _context.Contactars.Add(contactar);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetContactar", new { id = contactar.idContactar }, contactar);
        }

        // DELETE: api/Contactars/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteContactar(int id)
        {
            var contactar = await _context.Contactars.FindAsync(id);
            if (contactar == null)
            {
                return NotFound();
            }

            _context.Contactars.Remove(contactar);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ContactarExists(int id)
        {
            return _context.Contactars.Any(e => e.idContactar == id);
        }
    }
}
