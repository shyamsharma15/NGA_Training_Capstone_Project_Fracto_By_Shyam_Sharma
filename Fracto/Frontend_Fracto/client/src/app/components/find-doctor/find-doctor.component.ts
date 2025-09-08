import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { DoctorsService, DoctorListItem } from '../../services/doctors.service';
import { SpecializationsService, Specialization } from '../../services/specializations.service';
import { Router } from '@angular/router';
@Component({
  selector: 'app-find-doctor',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './find-doctor.component.html',
  styleUrl: './find-doctor.component.scss'
})
export class FindDoctorComponent implements OnInit {
  cities: string[] = [];
  specializations: Specialization[] = [];
  city: string = '';
  specializationId: number = 0;
  date: string = ''; // yyyy-MM-dd (type="date" se aayega)
  loading = false;
  results: DoctorListItem[] = [];
  tried = false;
  minRating = 0;

  constructor(
    private doctors: DoctorsService,
    private specs: SpecializationsService,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.doctors.getCities().subscribe(c => this.cities = c);
    this.specs.getAll().subscribe(s => this.specializations = s);
  }

  search() {
    this.tried = true;
    this.loading = true;
    this.results = [];

    this.doctors.search(this.city, this.specializationId, this.date, this.minRating)
      .subscribe({
        next: (list) => {
          this.results = list;
          this.loading = false;
        },
        error: (err) => {
          console.error(err);
          this.loading = false;
          alert('Failed to load doctors');
        }
      });

   
  }

   viewSlots(doctorId: number) {
      this.router.navigate(['/doctor', doctorId], { queryParams: { date: this.date } });
    }
}
