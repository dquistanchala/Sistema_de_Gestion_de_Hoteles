import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ReservasService } from '../../services/reservas.service';
import { HabitacionesService } from '../../services/habitaciones.service';
import { HuespedesService } from '../../services/huespedes.service';
import { Reserva } from '../../models/reserva.model';
import { Habitacion } from '../../models/habitacion.model';
import { Huesped } from '../../models/huesped.model';

@Component({
  selector: 'app-reservas-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './reservas-list.html',
  styleUrl: './reservas-list.css'
})
export class ReservasListComponent implements OnInit {
  reservas: Reserva[] = [];
  habitaciones: Habitacion[] = [];
  huespedes: Huesped[] = [];

  nuevaReserva: Reserva = {
    habitacionId: 0,
    huespedId: 0,
    fechaEntrada: '',
    fechaSalida: '',
    estado: 'Activa'
  };

  constructor(
    private reservasService: ReservasService,
    private habitacionesService: HabitacionesService,
    private huespedesService: HuespedesService
  ) {}

  ngOnInit(): void {
    this.cargarReservas();
    this.cargarHabitaciones();
    this.cargarHuespedes();
  }

  cargarReservas(): void {
    this.reservasService.getReservas().subscribe({
      next: (data) => this.reservas = data,
      error: (err) => console.error('Error al cargar reservas', err)
    });
  }

  cargarHabitaciones(): void {
    this.habitacionesService.getHabitaciones().subscribe({
      next: (data) => this.habitaciones = data,
      error: (err) => console.error('Error al cargar habitaciones', err)
    });
  }

  cargarHuespedes(): void {
    this.huespedesService.getHuespedes().subscribe({
      next: (data) => this.huespedes = data,
      error: (err) => console.error('Error al cargar huéspedes', err)
    });
  }

  crear(): void {
    if (!this.nuevaReserva.habitacionId || !this.nuevaReserva.huespedId) {
      alert('Selecciona una habitación y un huésped.');
      return;
    }

    this.reservasService.crearReserva(this.nuevaReserva).subscribe({
      next: () => {
        this.cargarReservas();
        this.cargarHabitaciones();
        this.limpiarFormulario();
      },
      error: (err) => {
        console.error('Error al crear reserva', err);
        alert('No se pudo crear la reserva. Revisa las fechas.');
      }
    });
  }

  eliminar(id: number | undefined): void {
    if (!id) return;
    this.reservasService.eliminarReserva(id).subscribe({
      next: () => {
        this.cargarReservas();
        this.cargarHabitaciones();
      },
      error: (err) => console.error('Error al eliminar reserva', err)
    });
  }

  private limpiarFormulario(): void {
    this.nuevaReserva = {
      habitacionId: 0, huespedId: 0, fechaEntrada: '', fechaSalida: '', estado: 'Activa'
    };
  }
}