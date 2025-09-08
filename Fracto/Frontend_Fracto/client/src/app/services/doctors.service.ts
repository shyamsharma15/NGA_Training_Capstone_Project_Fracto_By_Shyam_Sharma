import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface DoctorListItem {
  doctorId: number;
  name: string;
  city: string;
  specializationId: number;
  specializationName: string;
  rating: number;
}

export interface TimeSlot {
  slot: string;
  isAvailable: boolean;
}

@Injectable({ providedIn: 'root' })
export class DoctorsService {
  private api = 'http://localhost:5152/api/Doctors';

  constructor(private http: HttpClient) {}

  getCities(): Observable<string[]> {
    return this.http.get<string[]>(`${this.api}/cities`);
  }

  //  getSpecializations() {
  //   // if you have specializations service, use that; otherwise keep
  //   return this.http.get<any>('http://localhost:5152/api/Specializations');
  // }

  search(city?: string, specializationId?: number, date?: string, minRating?: number): Observable<DoctorListItem[]> {
    let params = new HttpParams();
    if (city) params = params.set('city', city);
    if (specializationId && specializationId > 0) params = params.set('specializationId', specializationId);
    if (date) params = params.set('date', date); // format: YYYY-MM-DD
    if (minRating) params = params.set('minRating', minRating.toString());
    return this.http.get<DoctorListItem[]>(`${this.api}/search`, { params });
  }

    getSlots(doctorId: number, date: string) {
    return this.http.get<TimeSlot[]>(`${this.api}/${doctorId}/slots`, { params: new HttpParams().set('date', date) });
  }

    getDoctorById(id: number) {
    return this.http.get<any>(`${this.api}/${id}`);
  }

  //   //  Book appointment
  // bookAppointment(doctorId: number, date: string, slot: string, userId: number) {
  //   return this.http.post(`${this.api}/${doctorId}/appointments`, { date, slot, userId });
  // }

  // //  Cancel appointment
  // cancelAppointment(appointmentId: number) {
  //   return this.http.delete(`${this.api}/appointments/${appointmentId}`);
  // }


}
