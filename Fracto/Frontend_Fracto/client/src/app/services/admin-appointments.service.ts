import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface AdminAppointment {
  appointmentId: number;
  userName: string;
  doctorName: string;
  appointmentDate: string; // backend DateTime string form me bhej raha hoga
  timeSlot: string;
  status: string;
}

@Injectable({ providedIn: 'root' })
export class AdminAppointmentsService {
  private api = 'http://localhost:5152/api/admin/appointments';

  constructor(private http: HttpClient) {}

  getAll(): Observable<AdminAppointment[]> {
    return this.http.get<AdminAppointment[]>(this.api);
  }

  getById(id: number): Observable<AdminAppointment> {
    return this.http.get<AdminAppointment>(`${this.api}/${id}`);
  }

  create(payload: Partial<AdminAppointment>) {
    return this.http.post<AdminAppointment>(this.api, payload);
  }

  update(id: number, payload: Partial<AdminAppointment>) {
    return this.http.put(`${this.api}/${id}`, payload);
  }

  cancel(id: number) {
    return this.http.delete(`${this.api}/${id}`);
  }
}

