import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { SharedModule } from '../shared/shared-module';
import { StudentRoutingModule } from './student-routing-module';
import { StudentLayoutComponent } from './student-layout/student-layout.component';
import { StudentDashboardComponent } from './student-dashboard/student-dashboard.component';
import { StudentInternshipsComponent } from './student-internships/student-internships.component';
import { StudentApplicationsComponent } from './student-applications/student-applications.component';
import { StudentProfileComponent } from './student-profile/student-profile.component';
import { StudentFavoritesComponent } from './student-favorites/student-favorites.component';
import { ApplyModalComponent } from './apply-modal/apply-modal.component';
import { InternshipDetailsComponent } from './internship-details/internship-details.component';

@NgModule({
    declarations: [
        StudentLayoutComponent,
        StudentDashboardComponent,
        StudentInternshipsComponent,
        StudentApplicationsComponent,
        StudentProfileComponent,
        StudentFavoritesComponent,
        ApplyModalComponent,
        InternshipDetailsComponent
    ],
    imports: [
        CommonModule,
        SharedModule,
        StudentRoutingModule
    ]
})
export class StudentModule { }
