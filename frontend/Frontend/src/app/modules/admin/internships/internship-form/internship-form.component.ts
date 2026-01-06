import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatSelectModule } from '@angular/material/select';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatIconModule } from '@angular/material/icon';
import { TranslateModule } from '@ngx-translate/core';
import { InternshipsApiService } from '../../../../api-services/internships/internships-api.service';
import { CompanyProfilesApi, CompanyProfileDto } from '../../../../api-services/company-profiles/company-profiles-api';
import { SharedModule } from '../../../shared/shared-module';

@Component({
    selector: 'app-internship-form',
    standalone: true,
    imports: [
        CommonModule, ReactiveFormsModule, RouterModule, MatFormFieldModule, MatInputModule,
        MatSelectModule, MatCheckboxModule, MatButtonModule, MatIconModule, TranslateModule, SharedModule
    ],
    template: `
    <div class="page-header">
      <div class="title-section">
        <button mat-icon-button routerLink="/admin/internships">
          <mat-icon>arrow_back</mat-icon>
        </button>
        <h1>{{ (isEdit ? 'COMMON.EDIT' : 'COMMON.CREATE') | translate }} {{ 'ADMIN_PANEL.MENU.INTERNSHIPS' | translate }}</h1>
      </div>
    </div>

    <div class="content-card">
      <form [formGroup]="form" (ngSubmit)="onSubmit()">
        <div class="form-grid">
          <mat-form-field appearance="outline">
            <mat-label>{{ 'COMMON.NAME' | translate }}</mat-label>
            <input matInput formControlName="name" placeholder="Software Engineer Intern">
          </mat-form-field>

          <mat-form-field appearance="outline">
            <mat-label>{{ 'INTERNSHIPS.TABLE.LOCATION' | translate }}</mat-label>
            <input matInput formControlName="location" placeholder="Remote / Sarajevo">
          </mat-form-field>

          <mat-form-field appearance="outline">
            <mat-label>{{ 'INTERNSHIPS.TABLE.DURATION' | translate }}</mat-label>
            <input matInput type="number" formControlName="durationMonths" placeholder="3">
          </mat-form-field>

          <mat-form-field appearance="outline">
            <mat-label>{{ 'INTERNSHIPS.TABLE.COMPANY' | translate }}</mat-label>
            <mat-select formControlName="companyId">
              <mat-option *ngFor="let company of companies" [value]="company.id">
                {{ company.name }}
              </mat-option>
            </mat-select>
          </mat-form-field>
        </div>

        <mat-form-field appearance="outline" class="full-width">
          <mat-label>{{ 'COMMON.DESCRIPTION' | translate }}</mat-label>
          <textarea matInput formControlName="description" rows="5"></textarea>
        </mat-form-field>

        <div class="form-actions">
          <div class="spacer"></div>
          
          <button mat-button type="button" routerLink="/admin/internships">
            {{ 'COMMON.CANCEL' | translate }}
          </button>
          <button mat-raised-button color="primary" type="submit" [disabled]="form.invalid || loading">
            <mat-icon *ngIf="!loading">{{ isEdit ? 'save' : 'add' }}</mat-icon>
            {{ (isEdit ? 'COMMON.SAVE' : 'COMMON.CREATE') | translate }}
          </button>
        </div>
      </form>
    </div>
  `,
    styles: [`
    .page-header {
      margin-bottom: 2rem;
      .title-section {
        display: flex;
        align-items: center;
        gap: 1rem;
        h1 { margin: 0; color: white; font-size: 1.5rem; }
        button { color: white; }
      }
    }
    .content-card {
      background-color: #1f2937;
      border: 1px solid #374151;
      border-radius: 12px;
      padding: 2rem;
    }
    .form-grid {
      display: grid;
      grid-template-columns: 1fr 1fr;
      gap: 1rem;
    }
    .full-width { width: 100%; }
    .form-actions {
      display: flex;
      align-items: center;
      gap: 1rem;
      margin-top: 1rem;
      color: white;
    }
    .spacer { flex: 1; }
    ::ng-deep {
        .mat-mdc-form-field-label, .mat-mdc-form-field-input-control, .mat-mdc-select-value, .mat-mdc-select-arrow {
            color: white !important;
        }
        .mdc-text-field--outlined:not(.mdc-text-field--disabled) .mdc-notched-outline__leading,
        .mdc-text-field--outlined:not(.mdc-text-field--disabled) .mdc-notched-outline__notch,
        .mdc-text-field--outlined:not(.mdc-text-field--disabled) .mdc-notched-outline__trailing {
            border-color: rgba(255, 255, 255, 0.3) !important;
        }
        .mat-mdc-checkbox label { color: white !important; }
        .mat-mdc-option { background-color: #1f2937 !important; color: white !important; }
        .mat-mdc-select-panel { background-color: #1f2937 !important; }
    }
  `]
})
export class InternshipFormComponent implements OnInit {
    private fb = inject(FormBuilder);
    private api = inject(InternshipsApiService);
    private companyApi = inject(CompanyProfilesApi);
    private router = inject(Router);
    private route = inject(ActivatedRoute);

    form!: FormGroup;
    isEdit = false;
    id?: number;
    companies: CompanyProfileDto[] = [];
    loading = false;

    ngOnInit() {
        this.initForm();
        this.loadCompanies();

        const idParam = this.route.snapshot.paramMap.get('id');
        if (idParam) {
            this.id = Number(idParam);
            this.isEdit = true;
            this.loadInternship(this.id);
        }
    }

    private initForm() {
        this.form = this.fb.group({
            name: ['', Validators.required],
            description: ['', Validators.required],
            location: ['', Validators.required],
            durationMonths: [3, [Validators.required, Validators.min(1)]],
            companyId: [null, Validators.required],
            isActive: [true]
        });
    }

    private loadCompanies() {
        this.companyApi.list().subscribe({
            next: (data) => this.companies = data,
            error: (err) => console.error('Error loading companies', err)
        });
    }

    private loadInternship(id: number) {
        this.api.getById(id).subscribe({
            next: (data) => {
                this.form.patchValue({
                    name: data.name,
                    description: data.description,
                    location: data.location,
                    durationMonths: data.durationMonths,
                    companyId: data.companyId,
                    isActive: data.isActive
                });
            },
            error: (err) => console.error('Error loading internship', err)
        });
    }

    onSubmit() {
        if (this.form.invalid) return;

        this.loading = true;
        const body = this.form.value;

        if (this.isEdit) {
            this.api.update(this.id!, { ...body, id: this.id }).subscribe({
                next: () => this.router.navigate(['/admin/internships']),
                error: (err) => {
                    console.error('Update error', err);
                    this.loading = false;
                }
            });
        } else {
            this.api.create(body).subscribe({
                next: () => this.router.navigate(['/admin/internships']),
                error: (err) => {
                    console.error('Create error', err);
                    this.loading = false;
                }
            });
        }
    }
}
