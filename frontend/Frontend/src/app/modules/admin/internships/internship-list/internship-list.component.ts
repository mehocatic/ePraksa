import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatTableModule } from '@angular/material/table';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { TranslateModule } from '@ngx-translate/core';
import { InternshipsApiService } from '../../../../api-services/internships/internships-api.service';
import { InternshipDto } from '../../../../api-services/internships/internships-api.model';
import { Observable } from 'rxjs';

@Component({
  selector: 'app-internship-list',
  standalone: true,
  imports: [CommonModule, MatTableModule, MatIconModule, MatButtonModule, TranslateModule],
  template: `
    <div class="page-header">
      <div class="header-content">
        <h1>{{ 'INTERNSHIPS.TITLE' | translate }}</h1>
        <p>{{ 'INTERNSHIPS.SUBTITLE' | translate }}</p>
      </div>
    </div>

    <div class="content-card">
      <table mat-table [dataSource]="internships$" class="full-width-table">
        <!-- Name Column -->
        <ng-container matColumnDef="name">
          <th mat-header-cell *matHeaderCellDef>{{ 'INTERNSHIPS.TABLE.NAME' | translate }}</th>
          <td mat-cell *matCellDef="let element">{{ element.name }}</td>
        </ng-container>

        <!-- Company Column -->
        <ng-container matColumnDef="company">
          <th mat-header-cell *matHeaderCellDef>{{ 'INTERNSHIPS.TABLE.COMPANY' | translate }}</th>
          <td mat-cell *matCellDef="let element">{{ element.companyName }}</td>
        </ng-container>

        <!-- Location Column -->
        <ng-container matColumnDef="location">
          <th mat-header-cell *matHeaderCellDef>{{ 'INTERNSHIPS.TABLE.LOCATION' | translate }}</th>
          <td mat-cell *matCellDef="let element">{{ element.location }}</td>
        </ng-container>

        <!-- Duration Column -->
        <ng-container matColumnDef="duration">
          <th mat-header-cell *matHeaderCellDef>{{ 'INTERNSHIPS.TABLE.DURATION' | translate }}</th>
          <td mat-cell *matCellDef="let element">{{ element.durationMonths }}</td>
        </ng-container>

        <!-- Date Posted Column -->
        <ng-container matColumnDef="datePosted">
          <th mat-header-cell *matHeaderCellDef>{{ 'INTERNSHIPS.TABLE.DATE_POSTED' | translate }}</th>
          <td mat-cell *matCellDef="let element">{{ element.datePosted | date:'mediumDate' }}</td>
        </ng-container>

        <!-- Status Column -->
        <ng-container matColumnDef="status">
          <th mat-header-cell *matHeaderCellDef>{{ 'INTERNSHIPS.TABLE.STATUS' | translate }}</th>
          <td mat-cell *matCellDef="let element">
            <span class="status-badge" [class.active]="element.isActive">
              {{ (element.isActive ? 'COMMON.ACTIVE' : 'COMMON.INACTIVE') | translate }}
            </span>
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

    .status-badge {
      display: inline-flex;
      padding: 0.25rem 0.625rem;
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
  internships$!: Observable<InternshipDto[]>;
  displayedColumns = ['name', 'company', 'location', 'duration', 'datePosted', 'status'];

  ngOnInit() {
    this.internships$ = this.api.list();
  }
}
