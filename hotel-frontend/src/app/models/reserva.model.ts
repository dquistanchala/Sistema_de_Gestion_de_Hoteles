export interface Reserva {
  reservaId?: number;
  habitacionId: number;
  huespedId: number;
  fechaEntrada: string;
  fechaSalida: string;
  estado?: string;

  habitacion?: {
    habitacionId: number;
    numero: string;
    tipo: string;
    precio: number;
    disponible: boolean;
  };
  huesped?: {
    huespedId: number;
    nombre: string;
    apellido: string;
    email: string;
    telefono?: string;
  };
}