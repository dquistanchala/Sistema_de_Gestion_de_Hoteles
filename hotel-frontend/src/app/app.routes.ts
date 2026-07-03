import { Routes } from '@angular/router';
import { HabitacionesListComponent } from './components/habitaciones-list/habitaciones-list';
import { HuespedesListComponent } from './components/huespedes-list/huespedes-list';
import { ReservasListComponent } from './components/reservas-list/reservas-list';

export const routes: Routes = [
  { path: '', redirectTo: 'habitaciones', pathMatch: 'full' },
  { path: 'habitaciones', component: HabitacionesListComponent },
  { path: 'huespedes', component: HuespedesListComponent },
  { path: 'reservas', component: ReservasListComponent }
];