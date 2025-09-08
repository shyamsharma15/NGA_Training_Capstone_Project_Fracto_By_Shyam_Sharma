import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { AdminAppointmentsService, AdminAppointment } from '../../services/admin-appointments.service';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'app-admin-appointment-detail',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './admin-appointment-detail.component.html',
  styleUrl: './admin-appointment-detail.component.scss'
})
export class AdminAppointmentDetailComponent implements OnInit {
  id = 0;
  appt: AdminAppointment | null = null;
  loading = false;
  // fields for editing / creating:
  userId = 0;
  doctorId = 0;
  date = new Date().toISOString().slice(0,10);
  timeSlot = '09:00 AM - 09:30 AM';
  status = 'Booked';

  // optional lists to help admin (if endpoints exist)
  doctors: any[] = [];
  users: any[] = [];

  constructor(
    private route: ActivatedRoute,
    private svc: AdminAppointmentsService,
    private http: HttpClient,
    private router: Router
  ) {}

  ngOnInit(): void {
    const param = this.route.snapshot.paramMap.get('id');
    if (param) {
      this.id = +param;
      this.load();
    } else {
      this.loadHelpers();
    }
  }

  load() {
    this.loading = true;
    this.svc.getById(this.id).subscribe({
      next: (r) => {
        this.appt = r;
        // this.userId = r.userId;
        // this.doctorId = r.doctorId;
        this.date = r.appointmentDate.slice(0,10);
        this.timeSlot = r.timeSlot;
        this.status = r.status;
        this.loading = false;
        this.loadHelpers();
      },
      error: (e) => { console.error(e); this.loading = false; alert('Failed to load'); }
    });
  }

  // try to fetch doctors and users lists to populate dropdowns (optional backend endpoints assumed)
  loadHelpers() {
    this.http.get<any[]>('http://localhost:5152/api/Doctors').subscribe({ next: d => this.doctors = d, error: () => {} });
    this.http.get<any[]>('http://localhost:5152/api/Users').subscribe({ next: u => this.users = u, error: () => {} });
  }

  save() {
    if (this.id > 0) {
      // update existing
      this.svc.update(this.id, {
        appointmentDate: this.date,
        timeSlot: this.timeSlot,
        status: this.status
      }).subscribe({
        next: () => { alert('Updated'); this.router.navigate(['/admin/appointments']); },
        error: (e) => { console.error(e); alert('Update failed'); }
      });
    } else {
      // create new
      const payload: any = {
        userId: this.userId,
        doctorId: this.doctorId,
        appointmentDate: this.date,
        timeSlot: this.timeSlot,
        status: this.status
      };
      this.svc.create(payload).subscribe({
        next: (r) => { alert('Created'); this.router.navigate(['/admin/appointments']); },
        error: (e) => { console.error(e); alert('Create failed'); }
      });
    }
  }

  cancel() {
    if (!confirm('Cancel this appointment?')) return;
    if (this.id > 0) {
      this.svc.cancel(this.id).subscribe({
        next: () => { alert('Cancelled'); this.router.navigate(['/admin/appointments']); },
        error: e => { console.error(e); alert('Cancel failed'); }
      });
    }
  }
}

