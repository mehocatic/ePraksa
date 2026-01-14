import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { SharedModule } from '../shared/shared-module';
import { CompanyRoutingModule } from './company-routing.module';
import { DragDropModule } from '@angular/cdk/drag-drop';

import { CompanyLayoutComponent } from './company-layout/company-layout.component';
import { CompanyDashboardComponent } from './company-dashboard/company-dashboard.component';
import { CompanyInternshipsComponent } from './company-internships/company-internships.component';
import { TranslateModule } from '@ngx-translate/core';
import { CompanyInternshipCreateComponent } from './company-internships/company-internship-create/company-internship-create.component';
import { CompanyInternshipViewComponent } from './company-internships/company-internship-view/company-internship-view.component';

@NgModule({
  declarations: [
    CompanyLayoutComponent,
    CompanyDashboardComponent,
    CompanyInternshipsComponent,
    CompanyInternshipCreateComponent,
    CompanyInternshipViewComponent,
  ],
  imports: [
    CommonModule,
    SharedModule,
    CompanyRoutingModule,
    DragDropModule,
    TranslateModule
  ]
})
export class CompanyModule { }
