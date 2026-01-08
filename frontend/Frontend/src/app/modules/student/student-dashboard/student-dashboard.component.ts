// Student Dashboard Component
import { Component, inject } from '@angular/core';
import { AuthFacadeService } from '../../../core/services/auth/auth-facade.service';

@Component({
    selector: 'app-student-dashboard',
    standalone: false,
    templateUrl: './student-dashboard.component.html',
    styleUrl: './student-dashboard.component.scss'
})
export class StudentDashboardComponent {
    auth = inject(AuthFacadeService);

    get username(): string {
        const email = this.auth.currentUser()?.email;
        return email ? email.split('@')[0] : 'Student';
    }
}
