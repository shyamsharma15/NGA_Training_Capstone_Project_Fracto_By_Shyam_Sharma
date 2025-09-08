import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Specialization {
  specializationId: number;
  specializationName: string;
}

@Injectable({ providedIn: 'root' })
export class SpecializationsService {
  private api = 'http://localhost:5152/api/Specializations';

  constructor(private http: HttpClient) {}

  getAll(): Observable<Specialization[]> {
    return this.http.get<Specialization[]>(this.api);
  }
}
