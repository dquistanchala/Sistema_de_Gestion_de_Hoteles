using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HotelAPI.Data;
using HotelAPI.Models;

namespace HotelAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HabitacionesController : ControllerBase
    {
        private readonly HotelContext _context;

        public HabitacionesController(HotelContext context)
        {
            _context = context;
        }

        // GET: api/habitaciones
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Habitacion>>> GetHabitaciones()
        {
            return await _context.Habitaciones.ToListAsync();
        }

        // GET: api/habitaciones/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Habitacion>> GetHabitacion(int id)
        {
            var habitacion = await _context.Habitaciones.FindAsync(id);
            if (habitacion == null) return NotFound();
            return habitacion;
        }

        // POST: api/habitaciones
        [HttpPost]
        public async Task<ActionResult<Habitacion>> CrearHabitacion(Habitacion habitacion)
        {
            _context.Habitaciones.Add(habitacion);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetHabitacion), new { id = habitacion.HabitacionId }, habitacion);
        }

        // PUT: api/habitaciones/5
        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarHabitacion(int id, Habitacion habitacion)
        {
            if (id != habitacion.HabitacionId) return BadRequest();

            _context.Entry(habitacion).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/habitaciones/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarHabitacion(int id)
        {
            var habitacion = await _context.Habitaciones.FindAsync(id);
            if (habitacion == null) return NotFound();

            _context.Habitaciones.Remove(habitacion);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
