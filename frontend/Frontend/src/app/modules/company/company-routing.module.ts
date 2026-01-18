import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { CompanyLayoutComponent } from './company-layout/company-layout.component';
import { CompanyDashboardComponent } from './company-dashboard/company-dashboard.component';
import { CompanyInternshipsComponent } from './company-internships/company-internships.component';
import { CompanyInternshipCreateComponent } from './company-internships/company-internship-create/company-internship-create.component';
import { CompanyInternshipViewComponent } from './company-internships/company-internship-view/company-internship-view.component';

const routes: Routes = [
  {
    path: '',
    component: CompanyLayoutComponent,
    children: [
      { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
      { path: 'dashboard', component: CompanyDashboardComponent },
      { path: 'internships/create', component: CompanyInternshipCreateComponent },
      { path: 'internships', component: CompanyInternshipsComponent },
      { path: 'internships/:id/view', component: CompanyInternshipViewComponent },
      { path: 'internships/:id/edit', component: CompanyInternshipCreateComponent },

      // { path: 'applications', component: CompanyApplicationsComponent },
      // { path: 'profile', component: CompanyProfileComponent },
    ]
  }
];


@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class CompanyRoutingModule { }
