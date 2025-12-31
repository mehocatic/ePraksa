import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatTableModule } from '@angular/material/table';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { TranslateModule } from '@ngx-translate/core';
import { StudentProfilesApi, StudentProfileDto } from '../../../../api-services/student-profiles/student-profiles-api';
import { Observable } from 'rxjs';

@Component({
  selector: 'app-student-profile-list',
  standalone: true,
  imports: [CommonModule, MatTableModule, MatIconModule, MatButtonModule, TranslateModule],
  template: `
    <div class="page-header">
      <div class="header-content">
        <h1>{{ 'STUDENT_PROFILES.TITLE' | translate }}</h1>
        <p>{{ 'STUDENT_PROFILES.SUBTITLE' | translate }}</p>
      </div>
    </div>

    <div class="content-card">
      <table mat-table [dataSource]="students$" class="full-width-table">
        <!-- Name Column -->
        <ng-container matColumnDef="name">
          <th mat-header-cell *matHeaderCellDef>{{ 'STUDENT_PROFILES.TABLE.NAME' | translate }}</th>
          <td mat-cell *matCellDef="let element">{{ element.firstName }} {{ element.lastName }}</td>
        </ng-container>

        <!-- Faculty Column -->
        <ng-container matColumnDef="faculty">
          <th mat-header-cell *matHeaderCellDef>{{ 'STUDENT_PROFILES.TABLE.FACULTY' | translate }}</th>
          <td mat-cell *matCellDef="let element">{{ element.faculty || '-' }}</td>
        </ng-container>

        <!-- Birth Date Column -->
        <ng-container matColumnDef="birthDate">
          <th mat-header-cell *matHeaderCellDef>{{ 'STUDENT_PROFILES.TABLE.BIRTH_DATE' | translate }}</th>
          <td mat-cell *matCellDef="let element">{{ element.birthDate | date:'mediumDate' }}</td>
        </ng-container>

        <!-- Actions Column -->
        <ng-container matColumnDef="actions">
          <th mat-header-cell *matHeaderCellDef>{{ 'STUDENT_PROFILES.TABLE.ACTIONS' | translate }}</th>
          <td mat-cell *matCellDef="let element">
            <button mat-icon-button color="warn" (click)="delete(element.id)">
              <mat-icon>delete</mat-icon>
            </button>
          </td>
        </ng-container>

        <tr mat-header-row *matHeaderRowDef="displayedColumns"></tr>
        <tr mat-row *matRowDef="let row; columns: displayedColumns;"></tr>
      </table>

      <div *ngIf="(students$ | async)?.length === 0" class="no-data">
        <mat-icon>group_off</mat-icon>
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

    .no-data {
      padding: 4rem 2rem;
      text-align: center;
      color: #9ca3af;
      mat-icon { font-size: 48px; width: 48px; height: 48px; margin-bottom: 1rem; }
    }
  `]
})
export class StudentProfileListComponent implements OnInit {
  private api = inject(StudentProfilesApi);
  students$!: Observable<StudentProfileDto[]>;
  displayedColumns = ['name', 'faculty', 'birthDate', 'actions'];

  ngOnInit() {
    this.students$ = this.api.list();
  }

  delete(id: number) {
    if (confirm('Are you sure you want to delete this profile?')) {
      this.api.delete(id).subscribe(() => this.ngOnInit());
    }
  }
}
