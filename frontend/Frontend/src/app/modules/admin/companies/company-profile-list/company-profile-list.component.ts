import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatTableModule } from '@angular/material/table';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { TranslateModule } from '@ngx-translate/core';
import { CompanyProfilesApi, CompanyProfileDto } from '../../../../api-services/company-profiles/company-profiles-api';
import { Observable } from 'rxjs';

@Component({
    selector: 'app-company-profile-list',
    standalone: true,
    imports: [CommonModule, MatTableModule, MatIconModule, MatButtonModule, TranslateModule],
    template: `
    <div class="page-header">
      <div class="header-content">
        <h1>{{ 'COMPANY_PROFILES.TITLE' | translate }}</h1>
        <p>{{ 'COMPANY_PROFILES.SUBTITLE' | translate }}</p>
      </div>
    </div>

    <div class="content-card">
      <table mat-table [dataSource]="companies$" class="full-width-table">
        <!-- Name Column -->
        <ng-container matColumnDef="name">
          <th mat-header-cell *matHeaderCellDef>{{ 'COMPANY_PROFILES.TABLE.NAME' | translate }}</th>
          <td mat-cell *matCellDef="let element">{{ element.name }}</td>
        </ng-container>

        <!-- Website Column -->
        <ng-container matColumnDef="website">
          <th mat-header-cell *matHeaderCellDef>{{ 'COMPANY_PROFILES.TABLE.WEBSITE' | translate }}</th>
          <td mat-cell *matCellDef="let element">
            <a [href]="element.website" target="_blank" *ngIf="element.website" class="inline-link">
              {{ element.website }}
            </a>
            <span *ngIf="!element.website">-</span>
          </td>
        </ng-container>

        <!-- City Column -->
        <ng-container matColumnDef="city">
          <th mat-header-cell *matHeaderCellDef>{{ 'COMPANY_PROFILES.TABLE.CITY' | translate }}</th>
          <td mat-cell *matCellDef="let element">{{ element.cityName || '-' }}</td>
        </ng-container>

        <!-- Email Column -->
        <ng-container matColumnDef="email">
          <th mat-header-cell *matHeaderCellDef>{{ 'COMPANY_PROFILES.TABLE.EMAIL' | translate }}</th>
          <td mat-cell *matCellDef="let element">{{ element.userEmail }}</td>
        </ng-container>

        <!-- Actions Column -->
        <ng-container matColumnDef="actions">
          <th mat-header-cell *matHeaderCellDef>{{ 'COMPANY_PROFILES.TABLE.ACTIONS' | translate }}</th>
          <td mat-cell *matCellDef="let element">
            <button mat-icon-button color="warn" (click)="delete(element.id)">
              <mat-icon>delete</mat-icon>
            </button>
          </td>
        </ng-container>

        <tr mat-header-row *matHeaderRowDef="displayedColumns"></tr>
        <tr mat-row *matRowDef="let row; columns: displayedColumns;"></tr>
      </table>

      <div *ngIf="(companies$ | async)?.length === 0" class="no-data">
        <mat-icon>domain_disabled</mat-icon>
        <p>{{ 'COMMON.NO_DATA' | translate }}</p>
      </div>
    </div>
  `,
    styles: [`
    .page-header {
      margin-bottom: 2rem;
      h1 { margin: 0; font-size: 1.875rem; font-weight: 700; color: #ffffff; }
      p { margin: 0.5rem 0 0; color: #e5e7eb; }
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

      th { color: #e5e7eb; font-weight: 600; text-transform: uppercase; font-size: 0.75rem; letter-spacing: 0.05em; border-bottom-color: #374151; }
      td { color: #ffffff; border-bottom-color: #374151; font-size: 0.9rem; }

      tr:hover { background-color: rgba(255, 255, 255, 0.02); }
    }

    .inline-link {
      color: #3b82f6;
      text-decoration: none;
      &:hover { text-decoration: underline; }
    }

    .no-data {
      padding: 4rem 2rem;
      text-align: center;
      color: #9ca3af;
      mat-icon { font-size: 48px; width: 48px; height: 48px; margin-bottom: 1rem; }
    }
  `]
})
export class CompanyProfileListComponent implements OnInit {
    private api = inject(CompanyProfilesApi);
    companies$!: Observable<CompanyProfileDto[]>;
    displayedColumns = ['name', 'website', 'city', 'email', 'actions'];

    ngOnInit() {
        this.companies$ = this.api.list();
    }

    delete(id: number) {
        if (confirm('Are you sure you want to delete this company?')) {
            this.api.delete(id).subscribe(() => this.ngOnInit());
        }
    }
}
