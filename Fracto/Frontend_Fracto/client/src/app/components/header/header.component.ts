import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-header',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './header.component.html',
  styleUrls: ['./header.component.scss']
})
export class HeaderComponent implements OnInit {
  menuOpen = false;
  currentUser: any = null;
  backendBase = 'http://localhost:5152';

  constructor(private router: Router, private authService: AuthService) {}

  toggleMenu() { this.menuOpen = !this.menuOpen; }
  closeMenu() { this.menuOpen = false; }

  ngOnInit(): void {
    //  Subscribe to currentUser observable (auto update on login/logout)
    this.authService.currentUser$.subscribe(user => {
      this.currentUser = user;
    });
  }

  getProfileImageUrl(): string | null {
    if (!this.currentUser?.profileImagePath) return null;
    const p = this.currentUser.profileImagePath;
    return p.startsWith('http') ? p : `${this.backendBase}${p}`;
  }

  logout() {
    this.authService.logout();
    this.router.navigate(['/login']);
  }
}

