import { Component, OnInit, inject } from '@angular/core';
import { StudentInternshipsApiService } from '../../../api-services/student-internships/student-internships-api.service';
import { StudentInternshipDto } from '../../../api-services/student-internships/student-internships-api.model';
import { MatDialog } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';
import { ApplyModalComponent } from '../apply-modal/apply-modal.component';
import { InternshipDto } from '../../../api-services/internships/internships-api.model';
import { filter } from 'rxjs';
import { FitConfirmDialogComponent } from '../../shared/components/fit-confirm-dialog/fit-confirm-dialog.component';
import { DialogConfig, DialogButton, DialogType } from '../../shared/models/dialog-config.model';

@Component({
  selector: 'app-student-applications',
  standalone: false,
  templateUrl: './student-applications.component.html',
  styleUrls: ['./student-applications.component.scss']
})
export class StudentApplicationsComponent implements OnInit {
  private applicationsApi = inject(StudentInternshipsApiService);
  private dialog = inject(MatDialog);
  private snackBar = inject(MatSnackBar);

  applications: StudentInternshipDto[] = [];
  isLoading = true;

  ngOnInit(): void {
    this.loadApplications();
  }

  private loadApplications(): void {
    this.isLoading = true;
    this.applicationsApi.list().subscribe({
      next: (data: StudentInternshipDto[]) => {
        this.applications = data;
        this.isLoading = false;
      },
      error: (err: any) => {
        console.error('Error loading applications', err);
        this.isLoading = false;
        this.snackBar.open('Failed to load applications', 'Close', { duration: 3000 });
      }
    });
  }

  onEdit(app: StudentInternshipDto): void {
    // Map StudentInternshipDto to InternshipDto temporarily for the modal
    const internship: Partial<InternshipDto> = {
      id: app.internshipId,
      name: app.internshipName,
      companyName: app.companyName
    };

    const dialogRef = this.dialog.open(ApplyModalComponent, {
      data: {
        internship: internship,
        isEdit: true,
        applicationId: app.id,
        initialMotivationLetter: app.motivationLetter
      },
      maxWidth: '440px',
      width: '100%'
    });

    dialogRef.afterClosed().pipe(filter(result => result)).subscribe(() => {
      this.loadApplications();
    });
  }

  onCancel(app: StudentInternshipDto): void {
    const dialogRef = this.dialog.open(FitConfirmDialogComponent, {
      data: {
        title: 'Stožiraj prijavu',
        message: `Da li ste sigurni da želite otkazati prijavu za "${app.internshipName}"?`,
        type: DialogType.WARNING,
        buttons: [
          { type: DialogButton.CANCEL, label: 'Ne, zadrži' },
          { type: DialogButton.DELETE, label: 'Da, otkaži' }
        ]
      } as DialogConfig
    });

    dialogRef.afterClosed().pipe(filter(result => result?.button === DialogButton.DELETE)).subscribe(() => {
      this.applicationsApi.delete(app.id).subscribe({
        next: () => {
          this.snackBar.open('Application cancelled successfully', 'Close', { duration: 3000 });
          this.loadApplications();
        },
        error: (err: any) => {
          const message = err.error?.message || 'Failed to cancel application';
          this.snackBar.open(message, 'Close', { duration: 5000 });
        }
      });
    });
  }
}
