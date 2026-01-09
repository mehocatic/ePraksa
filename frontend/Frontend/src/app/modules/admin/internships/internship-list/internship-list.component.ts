import { Component, inject, OnInit } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup } from '@angular/forms';
import { MatTableModule } from '@angular/material/table';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { TranslateModule } from '@ngx-translate/core';

import { InternshipsApiService } from '../../../../api-services/internships/internships-api.service';
import { InternshipDto, GetAllInternshipsQuery, UpdateInternshipCommand } from '../../../../api-services/internships/internships-api.model';
import { BehaviorSubject, Observable, switchMap } from 'rxjs';
import { SharedModule } from '../../../shared/shared-module';
import { FitConfirmDialogComponent } from '../../../shared/components/fit-confirm-dialog/fit-confirm-dialog.component';
import { DialogButton, DialogType } from '../../../shared/models/dialog-config.model';
import { MatSlideToggleChange } from '@angular/material/slide-toggle';
import { BaseListPagedComponent } from '../../../../core/components/base-classes/base-list-paged-component';

@Component({
  selector: 'app-internship-list',
  standalone: true,
  imports: [
    CommonModule, ReactiveFormsModule, MatFormFieldModule, MatInputModule, MatSelectModule, MatCheckboxModule,
    MatTableModule, MatIconModule, MatButtonModule, MatDialogModule, TranslateModule, RouterModule, SharedModule
  ],
  template: `
    <div class="page-header">
      <div class="header-content">
        <h1>{{ 'INTERNSHIPS.TITLE' | translate }}</h1>
        <p>{{ 'INTERNSHIPS.SUBTITLE' | translate }}</p>
        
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
            <button mat-raised-button color="primary" type="submit" [disabled]="isLoading">
              Search
            </button>
            <button mat-button type="button" (click)="onReset()" [disabled]="isLoading">
              Reset
            </button>
          </div>
        </form>
      </div>
    </div>

    <div class="content-card">
      <table mat-table [dataSource]="items" class="full-width-table">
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
            <div class="status-container">
                <mat-slide-toggle 
                  [checked]="element.isActive" 
                  (change)="toggleStatus(element, $event)"
                  color="primary"
                  [disabled]="isLoading">
                </mat-slide-toggle>
                <span class="status-text" [class.active]="element.isActive">
                  {{ (element.isActive ? 'COMMON.ACTIVE' : 'COMMON.INACTIVE') | translate }}
                </span>
            </div>
          </td>
        </ng-container>

        <ng-container matColumnDef="actions">
          <th mat-header-cell *matHeaderCellDef>Akcije</th>
          <td mat-cell *matCellDef="let element">
            <button mat-icon-button color="primary" (click)="editInternship(element.id)" matTooltip="Uredi" [disabled]="isLoading">
              <mat-icon>edit</mat-icon>
            </button>
            <button mat-icon-button color="warn" (click)="deleteInternship(element.id, element.name)" matTooltip="Obriši" [disabled]="isLoading">
              <mat-icon>delete</mat-icon>
            </button>
          </td>
        </ng-container>

        <tr mat-header-row *matHeaderRowDef="displayedColumns"></tr>
        <tr mat-row *matRowDef="let row; columns: displayedColumns;"></tr>
      </table>

      <div *ngIf="items.length === 0 && !isLoading" class="no-data">
        <mat-icon>info</mat-icon>
        <p>{{ 'COMMON.NO_DATA' | translate }}</p>
      </div>

      <app-fit-paginator-bar [vm]="this"></app-fit-paginator-bar>
    </div>
  `,
  styles: [`
    .page-header {
      margin-bottom: 2rem;
    }
    .page-header h1 { margin: 0 0 0.5rem 0; font-size: 1.875rem; font-weight: 700; color: #ffffff; }
    .page-header p { margin: 0; color: #e5e7eb; }

    .header-actions {
      margin-top: 1rem;
    }

    .filter-section {
      margin-top: 1.5rem;
      padding: 1.5rem;
      background: rgba(255,255,255,0.05);
      border: 1px solid rgba(255,255,255,0.1);
      border-radius: 12px;
      
      form {
        display: flex;
        gap: 1.5rem;
        flex-wrap: wrap;
        align-items: center;
      }

      ::ng-deep {
        .mat-mdc-form-field-subscript-wrapper { display: none; }
        
        .mat-mdc-form-field-label,
        .mat-mdc-form-field-input-control {
          color: white !important;
        }
        .mdc-text-field--outlined:not(.mdc-text-field--disabled) .mdc-notched-outline__leading,
        .mdc-text-field--outlined:not(.mdc-text-field--disabled) .mdc-notched-outline__notch,
        .mdc-text-field--outlined:not(.mdc-text-field--disabled) .mdc-notched-outline__trailing {
          border-color: rgba(255, 255, 255, 0.3) !important;
        }
        .mat-mdc-select-value, .mat-mdc-select-arrow {
            color: white !important;
        }
        .mat-mdc-checkbox label {
            color: white !important;
            font-size: 0.9rem;
            font-weight: 500;
        }
        .mdc-checkbox .mdc-checkbox__native-control:enabled:checked ~ .mdc-checkbox__background {
            background-color: #3b82f6 !important;
            border-color: #3b82f6 !important;
        }
      }
    }
    .filter-field { width: 180px; }
    .filter-checkbox { 
        display: flex;
        align-items: center;
        height: 56px;
        margin: 0;
        color: white;
    }
    .filter-actions { 
      margin-left: auto; 
      display: flex; 
      gap: 0.5rem; 
      height: 56px;
      align-items: center;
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

    .status-container {
      display: flex;
      align-items: center;
      gap: 0.75rem;
      width: 130px;
      
      .status-text {
          font-size: 0.85rem;
          font-weight: 500;
          color: #9ca3af;
          width: 70px;
          &.active { color: #86efac; }
      }
    }

    ::ng-deep .mat-mdc-slide-toggle {
        --mdc-switch-selected-focus-state-layer-color: #3b82f6;
        --mdc-switch-selected-handle-color: #3b82f6;
        --mdc-switch-selected-hover-state-layer-color: #3b82f6;
        --mdc-switch-selected-pressed-state-layer-color: #3b82f6;
        --mdc-switch-selected-track-color: rgba(59, 130, 246, 0.5);
    }

    .no-data {
      padding: 4rem 2rem;
      text-align: center;
      color: #9ca3af;
      mat-icon { font-size: 48px; width: 48px; height: 48px; margin-bottom: 1rem; }
    }
  `]
})
export class InternshipListComponent extends BaseListPagedComponent<InternshipDto, GetAllInternshipsQuery> implements OnInit {
  private api = inject(InternshipsApiService);
  private fb = inject(FormBuilder);
  private dialog = inject(MatDialog);
  private router = inject(Router);

  filterForm!: FormGroup;
  displayedColumns = ['name', 'company', 'location', 'duration', 'datePosted', 'status', 'actions'];

  constructor() {
    super();
    this.request = new GetAllInternshipsQuery();
    this.request.paging.pageSize = 6; // Default 6 items per page
  }

  ngOnInit() {
    this.initFilterForm();
    this.loadData();
  }

  private initFilterForm() {
    this.filterForm = this.fb.group({
      searchTerm: [''],
      location: [''],
      durationMin: [null],
      onlyActive: [false],
      companyId: [null]
    });
  }

  protected override loadPagedData(): void {
    this.startLoading();

    // Sync filter form with request
    this.request.searchTerm = this.filterForm.value.searchTerm || undefined;
    this.request.location = this.filterForm.value.location || undefined;
    this.request.durationMin = this.filterForm.value.durationMin || undefined;
    this.request.onlyActive = this.filterForm.value.onlyActive;
    this.request.companyId = this.filterForm.value.companyId || undefined;

    this.api.list(this.request).subscribe({
      next: (result) => {
        this.handlePageResult(result);
        this.stopLoading();
      },
      error: (err) => {
        this.stopLoading(err.message);
      }
    });
  }

  onSearch() {
    this.request.paging.page = 1;
    this.loadData();
  }

  onReset() {
    this.filterForm.reset({ onlyActive: false });
    this.request.paging.page = 1;
    this.loadData();
  }

  toggleStatus(element: InternshipDto, event: MatSlideToggleChange) {
    const updatedStatus = event.checked;

    const command: UpdateInternshipCommand = {
      id: element.id,
      name: element.name,
      description: element.description,
      durationMonths: element.durationMonths,
      location: element.location,
      isActive: updatedStatus,
      companyId: element.companyId
    };

    this.api.update(element.id, command).subscribe({
      next: () => {
        element.isActive = updatedStatus;
        console.log(`Status prakse "${element.name}" promijenjen u: ${updatedStatus ? 'Aktivna' : 'Neaktivna'}`);
      },
      error: (err) => {
        console.error('Toggle status error:', err);
        event.source.checked = !updatedStatus;
        this.loadData();
      }
    });
  }

  editInternship(id: number) {
    this.router.navigate(['/admin/internships/edit', id]);
  }

  deleteInternship(id: number, name: string) {
    const dialogRef = this.dialog.open(FitConfirmDialogComponent, {
      width: '400px',
      data: {
        type: DialogType.WARNING,
        titleKey: 'DIALOGS.TITLES.CONFIRM_DELETE',
        messageKey: 'DIALOGS.MESSAGES.DELETE_CONFIRM',
        messageParams: { name: name },
        buttons: [
          { type: DialogButton.CANCEL },
          { type: DialogButton.DELETE, color: 'warn' }
        ]
      }
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result && result.button === DialogButton.DELETE) {
        this.api.delete(id).subscribe({
          next: () => {
            this.loadData();
            console.log('Praksa obrisana!');
          },
          error: (err) => console.error('Delete error:', err)
        });
      }
    });
  }
}
