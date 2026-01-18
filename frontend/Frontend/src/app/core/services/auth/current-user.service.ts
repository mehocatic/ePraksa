// src/app/core/services/auth/current-user.service.ts
import { Injectable, inject, computed } from '@angular/core';
import { AuthFacadeService } from './auth-facade.service';

@Injectable({ providedIn: 'root' })
export class CurrentUserService {
  private auth = inject(AuthFacadeService);

  /** Signal koji UI može čitati (readonly) */
  currentUser = computed(() => this.auth.currentUser());

  isAuthenticated = computed(() => this.auth.isAuthenticated());
  isAdmin = computed(() => this.auth.isAdmin());
  isCompany = computed(() => this.auth.isCompany());
  isStudent = computed(() => this.auth.isStudent());

  get snapshot() {
    return this.auth.currentUser();
  }

  /** Route users based on their role: Admin → /admin/settings, Company → /company/dashboard, Student → /student/dashboard */
  getDefaultRoute(): string {
    const user = this.snapshot;
    if (!user) return '/auth/login';

    if (user.isAdmin) return '/admin/settings';
    if (user.isCompany) return '/company/dashboard';
    if (user.isStudent) return '/student/dashboard';

    // Fallback for authenticated users without specific roles
    return '/';
  }

}
