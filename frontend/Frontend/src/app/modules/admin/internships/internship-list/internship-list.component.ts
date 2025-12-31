import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup } from '@angular/forms';
import { MatTableModule } from '@angular/material/table';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatDialog, MatDialogModule } from '@angular/material/dialog'; // ✅ DODANO
import { TranslateModule } from '@ngx-translate/core';

import { InternshipsApiService } from '../../../../api-services/internships/internships-api.service';
import { InternshipDto, GetAllInternshipsQuery } from '../../../../api-services/internships/internships-api.model';
import { Observable } from 'rxjs';

@Component({
  selector: 'app-internship-list',
  standalone: true,
  imports: [
    CommonModule, ReactiveFormsModule, MatFormFieldModule, MatInputModule, MatSelectModule, MatCheckboxModule,
    MatTableModule, MatIconModule, MatButtonModule, MatDialogModule, TranslateModule // ✅ MatDialogModule
  ],
  template: `
    <div class="page-header">
      <div class="header-content">
        <h1>{{ 'INTERNSHIPS.TITLE' | translate }}</h1>
        <p>{{ 'INTERNSHIPS.SUBTITLE' | translate }}</p>
        
        <!-- ✅ CREATE DUGME -->
        <div class="header-actions">
          <button mat-raised-button color="primary" routerLink="/admin/internships/create">
            <mat-icon>add</mat-icon>
            {{ 'INTERNSHIPS.ADD_NEW' | translate }}
          </button>
        </div>
      </div> 
      
      <div class="filter-section">
        <form [formGroup]="filterForm" (ngSubmit)="onSearch()">
          <mat-form-field appearance="outline" class="filter-field">
            <mat-label>Search</mat-label>
            <input matInput formControlName="searchTerm" placeholder="Name, description...">
          </mat-form-field>
          
          <mat-form-field appearance="outline" class="filter-field">
            <mat-label>Location</mat-label>
            <input matInput formControlName="location" placeholder="Tuzla, Sarajevo...">
          </mat-form-field>
          
          <mat-form-field appearance="outline" class="filter-field">
            <mat-label>Min.month</mat-label>
            <input matInput type="number" min="0" formControlName="durationMin" placeholder="3">
          </mat-form-field>
          
          <mat-form-field appearance="outline" class="filter-field">
            <mat-label>Company</mat-label>
            <mat-select formControlName="companyId" placeholder="All companies">
              <mat-option [value]="null">All companies</mat-option>
              <mat-option value="5">Test IT company</mat-option>
            </mat-select>
          </mat-form-field>

          <mat-checkbox formControlName="onlyActive" class="filter-checkbox">
            Only active
          </mat-checkbox>

          <div class="filter-actions">
            <button mat-raised-button color="primary" type="submit">
              Search
            </button>
            <button mat-button type="button" (click)="onReset()">
              Reset
            </button>
          </div>
        </form>
      </div>
    </div>

    <div class="content-card">
      <table mat-table [dataSource]="internships$" class="full-width-table">
        <!-- ✅ SVE POSTOJEĆE KOLONE -->
        <ng-container matColumnDef="name">
          <th mat-header-cell *matHeaderCellDef>{{ 'INTERNSHIPS.TABLE.NAME' | translate }}</th>
          <td mat-cell *matCellDef="let element">{{ element.name }}</td>
        </ng-container>

        <ng-container matColumnDef="company">
          <th mat-header-cell *matHeaderCellDef>{{ 'INTERNSHIPS.TABLE.COMPANY' | translate }}</th>
          <td mat-cell *matCellDef="let element">{{ element.companyName }}</td>
        </ng-container>

        <ng-container matColumnDef="location">
          <th mat-header-cell *matHeaderCellDef>{{ 'INTERNSHIPS.TABLE.LOCATION' | translate }}</th>
          <td mat-cell *matCellDef="let element">{{ element.location }}</td>
        </ng-container>

        <ng-container matColumnDef="duration">
          <th mat-header-cell *matHeaderCellDef>{{ 'INTERNSHIPS.TABLE.DURATION' | translate }}</th>
          <td mat-cell *matCellDef="let element">{{ element.durationMonths }} mjes.</td>
        </ng-container>

        <ng-container matColumnDef="datePosted">
          <th mat-header-cell *matHeaderCellDef>{{ 'INTERNSHIPS.TABLE.DATE_POSTED' | translate }}</th>
          <td mat-cell *matCellDef="let element">{{ element.datePosted | date:'mediumDate' }}</td>
        </ng-container>

        <ng-container matColumnDef="status">
          <th mat-header-cell *matHeaderCellDef>{{ 'INTERNSHIPS.TABLE.STATUS' | translate }}</th>
          <td mat-cell *matCellDef="let element">
            <span class="status-badge" [class.active]="element.isActive">
              {{ (element.isActive ? 'COMMON.ACTIVE' : 'COMMON.INACTIVE') | translate }}
            </span>
          </td>
        </ng-container>

        <!-- ✅ NOVA ACTIONS KOLONA -->
        <ng-container matColumnDef="actions">
          <th mat-header-cell *matHeaderCellDef>Akcije</th>
          <td mat-cell *matCellDef="let element">
            <button mat-icon-button color="primary" (click)="editInternship(element.id)" matTooltip="Uredi">
              <mat-icon>edit</mat-icon>
            </button>
            <button mat-icon-button color="warn" (click)="deleteInternship(element.id)" matTooltip="Obriši">
              <mat-icon>delete</mat-icon>
            </button>
          </td>
        </ng-container>

        <tr mat-header-row *matHeaderRowDef="displayedColumns"></tr>
        <tr mat-row *matRowDef="let row; columns: displayedColumns;"></tr>
      </table>

      <div *ngIf="(internships$ | async)?.length === 0" class="no-data">
        <mat-icon>info</mat-icon>
        <p>{{ 'COMMON.NO_DATA' | translate }}</p>
      </div>
    </div>
  `,
  styles: [`
    .page-header {
      margin-bottom: 2rem;
    }
    .page-header h1 { margin: 0 0 0.5rem 0; font-size: 1.875rem; font-weight: 700; color: #ffffff; }
    .page-header p { margin: 0; color: #e5e7eb; }

    /* ✅ NOVI CSS za CREATE dugme */
    .header-actions {
      margin-top: 1rem;
    }

    .filter-section {
      margin-top: 1.5rem;
      padding: 1.5rem;
      background: rgba(255,255,255,0.05);
      border: 1px solid rgba(255,255,255,0.1);
      border-radius: 12px;
      display: flex;
      gap: 1rem;
      flex-wrap: wrap;
      align-items: end;
    }
    .filter-field { width: 200px; }
    .filter-checkbox { margin-left: auto; transform: translateY(8px); }
    .filter-actions { 
      margin-left: auto; 
      display: flex; 
      gap: 0.5rem; 
      transform: translateY(4px);
    }

    .content-card {
      background-color: #1f2937;
      border: 1px solid #374151;
      border-radius: 12px;
      overflow: hidden;
    }

    .full-width-table {
      width: 100%;
      background: transparent;
      th { 
        color: #e5e7eb; 
        font-weight: 600; 
        text-transform: uppercase; 
        font-size: 0.75rem; 
        letter-spacing: 0.05em; 
        border-bottom: 1px solid #374151; 
        padding: 1rem 0.75rem;
        &:last-child { text-align: right; width: 120px; }
      }
      td { 
        color: #ffffff; 
        border-bottom: 1px solid #374151; 
        font-size: 0.9rem;
        padding: 1rem 0.75rem;
        &:last-child { text-align: right; }
      }
      tr:hover { background-color: rgba(255, 255, 255, 0.02); }
    }

    .status-badge {
      display: inline-flex;
      padding: 0.25rem 0.75rem;
      border-radius: 9999px;
      font-size: 0.75rem;
      font-weight: 600;
      background-color: rgba(239, 68, 68, 0.1);
      color: #fca5a5;
      &.active {
        background-color: rgba(34, 197, 94, 0.1);
        color: #86efac;
      }
    }

    .no-data {
      padding: 4rem 2rem;
      text-align: center;
      color: #9ca3af;
      mat-icon { font-size: 48px; width: 48px; height: 48px; margin-bottom: 1rem; }
    }
  `]
})
export class InternshipListComponent implements OnInit {
  private api = inject(InternshipsApiService);
  private fb = inject(FormBuilder);
  private dialog = inject(MatDialog); // ✅ DODANO

  internships$!: Observable<InternshipDto[]>;
  filterForm!: FormGroup;
  displayedColumns = ['name', 'company', 'location', 'duration', 'datePosted', 'status', 'actions']; // ✅ + actions

  ngOnInit() {
    this.initFilterForm();
    this.loadInternships();
  }

  private initFilterForm() {
    this.filterForm = this.fb.group({
      searchTerm: [''],
      location: [''],
      durationMin: [null],
      onlyActive: [true],
      companyId: [null]
    });
  }

  loadInternships() {
    const filters: any = {
      paging: { page: 1, pageSize: 100 },
      companyId: this.filterForm.value.companyId || undefined,
      searchTerm: this.filterForm.value.searchTerm || undefined,
      onlyActive: Boolean(this.filterForm.value.onlyActive),
      location: this.filterForm.value.location || undefined,
      durationMin: this.filterForm.value.durationMin || undefined
    };
    this.internships$ = this.api.list(filters);
  }

  onSearch() {
    this.loadInternships();
  }

  onReset() {
    this.filterForm.reset({ onlyActive: true });
    this.loadInternships();
  }

  // ✅ CRUD METODE
  editInternship(id: number) {
    window.location.href = `/admin/internships/edit/${id}`;
  }

  deleteInternship(id: number) {
    if (confirm('Sigurno želiš obrisati ovu praksu?')) { // ✅ SIMPLIFIED bez MatDialog
      this.api.delete(id).subscribe({
        next: () => {
          this.loadInternships(); // refresh liste
          console.log('Praksa obrisana!');
        },
        error: (err) => console.error('Delete error:', err)
      });
    }
  }
}
