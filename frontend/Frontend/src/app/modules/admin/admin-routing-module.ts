import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { AdminLayoutComponent } from './admin-layout/admin-layout.component';
import { AdminSettingsComponent } from './admin-settings/admin-settings.component';
import { InternshipListComponent } from './internships/internship-list/internship-list.component';
import { InternshipFormComponent } from './internships/internship-form/internship-form.component';
import { StudentProfileListComponent } from './students/student-profile-list/student-profile-list.component';
import { CompanyProfileListComponent } from './companies/company-profile-list/company-profile-list.component';

const routes: Routes = [
  {
    path: '',
    component: AdminLayoutComponent,
    children: [
      {
        path: 'internships',
        component: InternshipListComponent,
      },
      {
        path: 'internships/create',
        component: InternshipFormComponent,
      },
      {
        path: 'internships/edit/:id',
        component: InternshipFormComponent,
      },
      {
        path: 'student-profiles',
        component: StudentProfileListComponent,
      },
      {
        path: 'company-profiles',
        component: CompanyProfileListComponent,
      },
      {
        path: 'settings',
        component: AdminSettingsComponent,
      },

      // default admin route – goes to internships
      {
        path: '',
        redirectTo: 'internships',
        pathMatch: 'full',
      },
    ],
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class AdminRoutingModule { }
