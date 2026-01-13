import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { SharedModule } from '../shared/shared-module';
import { CompanyRoutingModule } from './company-routing.module';

import { CompanyLayoutComponent } from './company-layout/company-layout.component';
import { CompanyDashboardComponent } from './company-dashboard/company-dashboard.component';
import { DragDropModule } from '@angular/cdk/drag-drop';


@NgModule({
  declarations: [
    CompanyLayoutComponent,
    CompanyDashboardComponent,
    
  ],
  imports: [
    CommonModule,
    SharedModule,
    CompanyRoutingModule,
    DragDropModule
   
  ]
})
export class CompanyModule { }
