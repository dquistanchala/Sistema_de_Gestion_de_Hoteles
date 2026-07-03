import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HabitacionesService } from '../../services/habitaciones.service';
import { Habitacion } from '../../models/habitacion.model';

@Component({
  selector: 'app-habitaciones-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './habitaciones-list.html',
  styleUrls: ['./habitaciones-list.css']
})
export class HabitacionesListComponent implements OnInit {

  habitaciones: Habitacion[] = [];

  nuevaHabitacion: Habitacion = {
    numero: '',
    tipo: '',
    precio: 0,
    disponible: true
  };

  constructor(private habitacionesService: HabitacionesService) {}

  ngOnInit(): void {
    this.cargarHabitaciones();
  }

  cargarHabitaciones(): void {
    this.habitacionesService.getHabitaciones().subscribe({
      next: (data) => this.habitaciones = data,
      error: (err) => console.error(err)
    });
  }

  crear(): void {
    this.habitacionesService.crearHabitacion(this.nuevaHabitacion).subscribe({
      next: () => {
        this.cargarHabitaciones();
        this.nuevaHabitacion = { numero: '', tipo: '', precio: 0, disponible: true };
      }
    });
  }

  eliminar(id?: number): void {
    if (!id) return;

    this.habitacionesService.eliminarHabitacion(id).subscribe({
      next: () => this.cargarHabitaciones()
    });
  }
}