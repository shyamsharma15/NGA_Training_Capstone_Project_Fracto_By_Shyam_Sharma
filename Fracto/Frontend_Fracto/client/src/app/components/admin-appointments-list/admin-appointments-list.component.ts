import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { AdminAppointmentsService, AdminAppointment } from '../../services/admin-appointments.service';

@Component({
  selector: 'app-admin-appointments-list',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './admin-appointments-list.component.html',
  styleUrl: './admin-appointments-list.component.scss'
})
export class AdminAppointmentsListComponent implements OnInit {
  appointments: AdminAppointment[] = [];
  loading = false;
  error = '';

  constructor(private svc: AdminAppointmentsService, private router: Router) {}

  ngOnInit(): void {
    this.load();
  }

  load() {
    this.loading = true;
    this.svc.getAll().subscribe({
      next: (res) => { this.appointments = res; this.loading = false; },
      error: (err) => { console.error(err); this.error = 'Failed to load appointments'; this.loading = false; }
    });
  }

  view(id: number) {
    this.router.navigate(['/admin/appointments', id]);
  }

  cancel(id: number) {
    if (!confirm('Cancel this appointment?')) return;
    this.svc.cancel(id).subscribe({
      next: () => { alert('Cancelled'); this.load(); },
      error: (e) => { console.error(e); alert('Cancel failed'); }
    });
  }
}
