import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { DoctorsService, TimeSlot } from '../../services/doctors.service';
import { AppointmentsService } from '../../services/appointments.service';

@Component({
  selector: 'app-doctor-detail',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './doctor-detail.component.html',
  styleUrl: './doctor-detail.component.scss'
})
export class DoctorDetailComponent implements OnInit {
  doctorId = 0;
  doctor: any = null;
  date = ''; // yyyy-mm-dd
  slots: TimeSlot[] = [];
  loading = false;
  booking = false;
   successMessage = '';
   errorMessage = '';

  // modal handling
  showModal = false;
  modalTitle = '';
  modalMessage = '';
  modalType: 'success' | 'error' | 'info' = 'info';

  constructor(
    private route: ActivatedRoute,
    private doctors: DoctorsService,
    private appts: AppointmentsService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.route.params.subscribe(p => {
      this.doctorId = +p['id'];
      this.loadDoctor();
      // if date query param passed from find page, use it; otherwise default to today
      const q = this.route.snapshot.queryParamMap.get('date');
      this.date = q ?? new Date().toISOString().slice(0,10);
      this.loadSlots();
    });
  }

  loadDoctor() {
    this.doctors.getDoctorById(this.doctorId).subscribe({
      next: d => this.doctor = d,
      error: err => {
        console.error(err);
        this.openModal('Error', 'Failed to load doctor details', 'error');
      }
    });
  }

  loadSlots() {
    if (!this.date) {
      this.openModal('Info', 'Pick a date first!', 'info');
      return;
    }
    this.loading = true;
    this.doctors.getSlots(this.doctorId, this.date).subscribe({
      next: s => { this.slots = s; this.loading = false; },
      error: e => {
        console.error(e);
        this.loading = false;
        this.openModal('Error', 'Failed to load slots', 'error');
      }
    });
  }

  book(slot: string) {
    if (!confirm(`Book ${slot} on ${this.date} with Dr. ${this.doctor?.name}?`)) return;
    this.booking = true;
    this.appts.book(this.doctorId, this.date, slot).subscribe({
      next: res => {
        this.booking = false;
        this.openModal('Success', `Appointment booked \nID: ${res.appointmentId}`, 'success');
        setTimeout(() => {
          this.closeModal();
          this.router.navigate(['/appointments']);
        }, 2000);
      },
      error: err => {
        this.booking = false;
        console.error(err);
        this.openModal('Error', 'Booking failed', 'error');
      }
    });
  }

  // modal functions
  openModal(title: string, message: string, type: 'success' | 'error' | 'info' = 'info') {
    this.modalTitle = title;
    this.modalMessage = message;
    this.modalType = type;
    this.showModal = true;
  }

  closeModal() {
    this.showModal = false;
  }
}
