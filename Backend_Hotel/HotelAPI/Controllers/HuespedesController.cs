using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HotelAPI.Data;
using HotelAPI.Models;

namespace HotelAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HuespedesController : ControllerBase
    {
        private readonly HotelContext _context;

        public HuespedesController(HotelContext context)
        {
            _context = context;
        }

        // GET: api/huespedes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Huesped>>> GetHuespedes()
        {
            return await _context.Huespedes.ToListAsync();
        }

        // GET: api/huespedes/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Huesped>> GetHuesped(int id)
        {
            var huesped = await _context.Huespedes.FindAsync(id);
            if (huesped == null) return NotFound();
            return huesped;
        }

        // POST: api/huespedes
        [HttpPost]
        public async Task<ActionResult<Huesped>> CrearHuesped(Huesped huesped)
        {
            _context.Huespedes.Add(huesped);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetHuesped), new { id = huesped.HuespedId }, huesped);
        }

        // PUT: api/huespedes/5
        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarHuesped(int id, Huesped huesped)
        {
            if (id != huesped.HuespedId) return BadRequest();

            _context.Entry(huesped).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/huespedes/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarHuesped(int id)
        {
            var huesped = await _context.Huespedes.FindAsync(id);
            if (huesped == null) return NotFound();

            _context.Huespedes.Remove(huesped);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
