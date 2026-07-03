import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HuespedesService } from '../../services/huespedes.service';
import { Huesped } from '../../models/huesped.model';

@Component({
  selector: 'app-huespedes-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './huespedes-list.html',
  styleUrl: './huespedes-list.css'
})
export class HuespedesListComponent implements OnInit {
  huespedes: Huesped[] = [];

  nuevoHuesped: Huesped = {
    nombre: '', apellido: '', email: '', telefono: ''
  };

  editando: boolean = false;

  constructor(private huespedesService: HuespedesService) {}

  ngOnInit(): void {
    this.cargarHuespedes();
  }

  cargarHuespedes(): void {
    this.huespedesService.getHuespedes().subscribe({
      next: (data) => this.huespedes = data,
      error: (err) => console.error('Error al cargar huéspedes', err)
    });
  }

  crear(): void {
    this.huespedesService.crearHuesped(this.nuevoHuesped).subscribe({
      next: () => {
        this.cargarHuespedes();
        this.limpiarFormulario();
      },
      error: (err) => console.error('Error al crear huésped', err)
    });
  }

  editar(huesped: Huesped): void {
    this.nuevoHuesped = { ...huesped };
    this.editando = true;
  }

  actualizar(): void {
    if (!this.nuevoHuesped.huespedId) return;

    this.huespedesService.actualizarHuesped(this.nuevoHuesped.huespedId, this.nuevoHuesped).subscribe({
      next: () => {
        this.cargarHuespedes();
        this.limpiarFormulario();
      },
      error: (err) => console.error('Error al actualizar huésped', err)
    });
  }

  eliminar(id: number | undefined): void {
    if (!id) return;
    this.huespedesService.eliminarHuesped(id).subscribe({
      next: () => this.cargarHuespedes(),
      error: (err) => console.error('Error al eliminar huésped', err)
    });
  }

  cancelarEdicion(): void {
    this.limpiarFormulario();
  }

  private limpiarFormulario(): void {
    this.nuevoHuesped = { nombre: '', apellido: '', email: '', telefono: '' };
    this.editando = false;
  }
}