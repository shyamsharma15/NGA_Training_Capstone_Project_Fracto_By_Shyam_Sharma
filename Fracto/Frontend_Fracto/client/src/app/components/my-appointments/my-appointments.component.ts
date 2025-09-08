import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AppointmentsService, AppointmentResponse } from '../../services/appointments.service';

@Component({
  selector: 'app-my-appointments',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './my-appointments.component.html',
  styleUrl: './my-appointments.component.scss'
})
export class MyAppointmentsComponent implements OnInit {
  appointments: AppointmentResponse[] = [];
  loading = false;

  constructor(private appts: AppointmentsService) {}

  ngOnInit(): void {
    this.load();
  }

  load() {
    this.loading = true;
    this.appts.getMyAppointments().subscribe({
      next: res => { this.appointments = res; this.loading = false; },
      error: err => { console.error(err); this.loading = false; alert('Failed to load'); }
    });
  }

  cancel(id: number) {
    if (!confirm('Cancel this appointment?')) return;
    this.appts.cancel(id).subscribe({
      next: () => { alert('Cancelled'); this.load(); },
      error: err => { console.error(err); alert('Cancel failed'); }
    });
  }
}
