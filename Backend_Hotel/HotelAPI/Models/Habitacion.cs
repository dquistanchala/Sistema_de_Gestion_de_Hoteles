namespace HotelAPI.Models
{
    public class Habitacion
    {
        public int HabitacionId { get; set; }
        public string Numero { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public bool Disponible { get; set; }

        // Una habitación puede tener muchas reservas
        public ICollection<Reserva>? Reservas { get; set; }
    }
}
