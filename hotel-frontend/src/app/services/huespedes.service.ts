import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Huesped } from '../models/huesped.model';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class HuespedesService {
  private apiUrl = `${environment.apiUrl}/Huespedes`;

  constructor(private http: HttpClient) {}

  getHuespedes(): Observable<Huesped[]> {
    return this.http.get<Huesped[]>(this.apiUrl);
  }

  getHuesped(id: number): Observable<Huesped> {
    return this.http.get<Huesped>(`${this.apiUrl}/${id}`);
  }

  crearHuesped(huesped: Huesped): Observable<Huesped> {
    return this.http.post<Huesped>(this.apiUrl, huesped);
  }

  actualizarHuesped(id: number, huesped: Huesped): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${id}`, huesped);
  }

  eliminarHuesped(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}