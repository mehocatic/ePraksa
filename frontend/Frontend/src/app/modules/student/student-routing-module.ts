import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { StudentLayoutComponent } from './student-layout/student-layout.component';
import { StudentDashboardComponent } from './student-dashboard/student-dashboard.component';
import { StudentInternshipsComponent } from './student-internships/student-internships.component';
import { InternshipDetailsComponent } from './internship-details/internship-details.component';
import { StudentApplicationsComponent } from './student-applications/student-applications.component';
import { StudentProfileComponent } from './student-profile/student-profile.component';
import { StudentFavoritesComponent } from './student-favorites/student-favorites.component';

const routes: Routes = [
    {
        path: '',
        component: StudentLayoutComponent,
        children: [
            {
                path: 'dashboard',
                component: StudentDashboardComponent
            },
            {
                path: 'internships/:id',
                component: InternshipDetailsComponent
            },
            {
                path: 'internships',
                component: StudentInternshipsComponent
            },
            {
                path: 'applications',
                component: StudentApplicationsComponent
            },
            {
                path: 'favorites',
                component: StudentFavoritesComponent
            },
            {
                path: 'profile',
                component: StudentProfileComponent
            },
            {
                path: '',
                redirectTo: 'dashboard',
                pathMatch: 'full'
            }
        ]
    }
];

@NgModule({
    imports: [RouterModule.forChild(routes)],
    exports: [RouterModule]
})
export class StudentRoutingModule { }
