import { Routes } from '@angular/router';
import { LoginComponent } from './components/login/login.component';
import { RegisterComponent } from './components/register/register.component';
import { FindDoctorComponent } from './components/find-doctor/find-doctor.component';
import { MyAppointmentsComponent } from './components/my-appointments/my-appointments.component';
import { DoctorDetailComponent } from './components/doctor-detail/doctor-detail.component';
import { AdminAppointmentDetailComponent } from './components/admin-appointment-detail/admin-appointment-detail.component';
import { AdminAppointmentsListComponent } from './components/admin-appointments-list/admin-appointments-list.component';
import { HomeComponent } from './components/home/home.component';
export const routes: Routes = [
  { path: '', component: HomeComponent },
  { path: 'login', component: LoginComponent },
  { path: 'register', component: RegisterComponent },
  { path: 'find', component: FindDoctorComponent },
  { path: 'doctor/:id', component: DoctorDetailComponent },
  { path: 'appointments', component: MyAppointmentsComponent },
  { path: '', redirectTo: 'login', pathMatch: 'full' },
  { path: 'admin/appointments', component: AdminAppointmentsListComponent },
  { path: 'admin/appointments/:id', component: AdminAppointmentDetailComponent },
  { path: '**', redirectTo: '' },
];
