namespace HotelAPI.Models
{
    public class Reserva
    {
        public int ReservaId { get; set; }
        public int HabitacionId { get; set; }
        public int HuespedId { get; set; }
        public DateTime FechaEntrada { get; set; }
        public DateTime FechaSalida { get; set; }
        public string Estado { get; set; } = "Activa";

        // Propiedades de navegación (para traer datos relacionados)
        public Habitacion? Habitacion { get; set; }
        public Huesped? Huesped { get; set; }
    }
}
