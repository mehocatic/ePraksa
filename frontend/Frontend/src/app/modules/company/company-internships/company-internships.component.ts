import { Component, OnInit, inject } from '@angular/core';
import { MatSlideToggleChange } from '@angular/material/slide-toggle';
import { Router } from '@angular/router';
import { MatDialog } from '@angular/material/dialog';

import { InternshipsApiService } from '../../../api-services/internships/internships-api.service';
import { GetAllInternshipsQuery } from '../../../api-services/internships/internships-api.model';
import { FitConfirmDialogComponent } from '../../shared/components/fit-confirm-dialog/fit-confirm-dialog.component';
import { DialogButton, DialogType } from '../../shared/models/dialog-config.model';

type InternshipCardVm = {
  id: number;
  title: string;
  location: string;
};

@Component({
  selector: 'app-company-internships',
  templateUrl: './company-internships.component.html',
  standalone: false,
  styleUrls: ['./company-internships.component.scss'],
})
export class CompanyInternshipsComponent implements OnInit {
  private internshipsApi = inject(InternshipsApiService);
  private router = inject(Router);
  private dialog = inject(MatDialog);

  // UI state
  onlyActive = false;
  createEnabled = false; // Create form/route will be implemented later.

  // Data
  internships: InternshipCardVm[] = [];

  ngOnInit(): void {
    this.loadInternships();
  }

  private loadInternships(): void {
    const req = new GetAllInternshipsQuery();
    req.paging.page = 1;
    req.paging.pageSize = 12;
    req.onlyActive = this.onlyActive;

    // Do not set companyId here; backend resolves it from the logged-in company user.
    this.internshipsApi.list(req).subscribe({
      next: (res) => {
        const items = res?.items ?? [];
        this.internships = items.map(x => ({
          id: x.id,
          title: x.name,
          location: x.location ?? '',
        }));
      },
      error: () => {
        this.internships = [];
      },
    });
  }

  onViewClick(id: number) {
    this.router.navigate(['/company/internships', id, 'view']);
  }

  setOnlyActive(event: MatSlideToggleChange): void {
    this.onlyActive = event.checked;
    this.loadInternships();
  }

  onEditClick(id: number): void {
    this.router.navigate(['/company/internships', id, 'edit']);
  }

  onCreateClick(): void {
    this.router.navigate(['/company/internships/create']);
  }

  onDeleteClick(item: InternshipCardVm): void {
    const dialogRef = this.dialog.open(FitConfirmDialogComponent, {
      data: {
        titleKey: 'DIALOGS.TITLES.CONFIRM_DELETE',
        messageKey: 'DIALOGS.MESSAGES.DELETE_CONFIRM',
        messageParams: { name: item.title },
        type: DialogType.WARNING,
        buttons: [
          { type: DialogButton.CANCEL },
          { type: DialogButton.DELETE, color: 'warn' }
        ]
      }
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result?.button === DialogButton.DELETE) {
        this.internshipsApi.delete(item.id).subscribe({
          next: () => {
            this.loadInternships();
          },
          error: (err) => {
            console.error('Delete failed:', err);
          }
        });
      }
    });
  }
}
