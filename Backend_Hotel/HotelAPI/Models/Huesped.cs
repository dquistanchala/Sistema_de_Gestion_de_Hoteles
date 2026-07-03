namespace HotelAPI.Models
{
    public class Huesped
    {
        public int HuespedId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Telefono { get; set; }

        // Un huésped puede tener muchas reservas
        public ICollection<Reserva>? Reservas { get; set; }
    }
}
