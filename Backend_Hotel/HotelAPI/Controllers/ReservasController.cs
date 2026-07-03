using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HotelAPI.Data;
using HotelAPI.Models;

namespace HotelAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReservasController : ControllerBase
    {
        private readonly HotelContext _context;

        public ReservasController(HotelContext context)
        {
            _context = context;
        }

        // GET: api/reservas
        // Incluye los datos de la habitación y el huésped relacionados
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Reserva>>> GetReservas()
        {
            return await _context.Reservas
                .Include(r => r.Habitacion)
                .Include(r => r.Huesped)
                .ToListAsync();
        }

        // GET: api/reservas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Reserva>> GetReserva(int id)
        {
            var reserva = await _context.Reservas
                .Include(r => r.Habitacion)
                .Include(r => r.Huesped)
                .FirstOrDefaultAsync(r => r.ReservaId == id);

            if (reserva == null) return NotFound();
            return reserva;
        }

        // POST: api/reservas
        [HttpPost]
        public async Task<ActionResult<Reserva>> CrearReserva(Reserva reserva)
        {
            // Validación simple: la fecha de salida debe ser posterior a la de entrada
            if (reserva.FechaSalida <= reserva.FechaEntrada)
                return BadRequest("La fecha de salida debe ser posterior a la fecha de entrada.");

            _context.Reservas.Add(reserva);

            // Marcamos la habitación como no disponible
            var habitacion = await _context.Habitaciones.FindAsync(reserva.HabitacionId);
            if (habitacion != null) habitacion.Disponible = false;

            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetReserva), new { id = reserva.ReservaId }, reserva);
        }

        // PUT: api/reservas/5
        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarReserva(int id, Reserva reserva)
        {
            if (id != reserva.ReservaId) return BadRequest();

            _context.Entry(reserva).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/reservas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarReserva(int id)
        {
            var reserva = await _context.Reservas.FindAsync(id);
            if (reserva == null) return NotFound();

            _context.Reservas.Remove(reserva);

            // Liberamos la habitación
            var habitacion = await _context.Habitaciones.FindAsync(reserva.HabitacionId);
            if (habitacion != null) habitacion.Disponible = true;

            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
