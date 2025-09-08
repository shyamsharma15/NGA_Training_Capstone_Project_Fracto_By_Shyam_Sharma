import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface AppointmentResponse {
  appointmentId: number;
  doctorId: number;
  doctorName: string;
  appointmentDate: string;
  timeSlot: string;
  status: string;
}

@Injectable({ providedIn: 'root' })
export class AppointmentsService {
  private api = 'http://localhost:5152/api/Appointments';

  constructor(private http: HttpClient) {}

  book(doctorId: number, date: string, timeSlot: string): Observable<AppointmentResponse> {
    const payload = { doctorId, appointmentDate: date, timeSlot };
    return this.http.post<AppointmentResponse>(this.api, payload);
  }

  getMyAppointments(): Observable<AppointmentResponse[]> {
    return this.http.get<AppointmentResponse[]>(`${this.api}/my`);
  }

  cancel(appointmentId: number) {
    return this.http.delete(`${this.api}/${appointmentId}`);
  }
}
