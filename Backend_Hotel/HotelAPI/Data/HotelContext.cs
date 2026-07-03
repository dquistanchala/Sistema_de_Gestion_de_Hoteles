using Microsoft.EntityFrameworkCore;
using HotelAPI.Models;

namespace HotelAPI.Data
{
    public class HotelContext : DbContext
    {
        public HotelContext(DbContextOptions<HotelContext> options) : base(options) { }

        public DbSet<Habitacion> Habitaciones { get; set; }
        public DbSet<Huesped> Huespedes { get; set; }
        public DbSet<Reserva> Reservas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ----- Habitaciones -----
            modelBuilder.Entity<Habitacion>(entity =>
            {
                entity.ToTable("Habitaciones");
                entity.HasKey(h => h.HabitacionId);
                entity.Property(h => h.HabitacionId).HasColumnName("habitacion_id");
                entity.Property(h => h.Numero).HasColumnName("numero");
                entity.Property(h => h.Tipo).HasColumnName("tipo");
                entity.Property(h => h.Precio).HasColumnName("precio");
                entity.Property(h => h.Disponible).HasColumnName("disponible");
            });

            // ----- Huespedes -----
            modelBuilder.Entity<Huesped>(entity =>
            {
                entity.ToTable("Huespedes");
                entity.HasKey(h => h.HuespedId);
                entity.Property(h => h.HuespedId).HasColumnName("huesped_id");
                entity.Property(h => h.Nombre).HasColumnName("nombre");
                entity.Property(h => h.Apellido).HasColumnName("apellido");
                entity.Property(h => h.Email).HasColumnName("email");
                entity.Property(h => h.Telefono).HasColumnName("telefono");
            });

            // ----- Reservas -----
            modelBuilder.Entity<Reserva>(entity =>
            {
                entity.ToTable("Reservas");
                entity.HasKey(r => r.ReservaId);
                entity.Property(r => r.ReservaId).HasColumnName("reserva_id");
                entity.Property(r => r.HabitacionId).HasColumnName("habitacion_id");
                entity.Property(r => r.HuespedId).HasColumnName("huesped_id");
                entity.Property(r => r.FechaEntrada).HasColumnName("fecha_entrada");
                entity.Property(r => r.FechaSalida).HasColumnName("fecha_salida");
                entity.Property(r => r.Estado).HasColumnName("estado");

                entity.HasOne(r => r.Habitacion)
                      .WithMany(h => h.Reservas)
                      .HasForeignKey(r => r.HabitacionId);

                entity.HasOne(r => r.Huesped)
                      .WithMany(h => h.Reservas)
                      .HasForeignKey(r => r.HuespedId);
            });
        }
    }
}
