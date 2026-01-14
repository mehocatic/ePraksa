import { Component, OnInit, inject } from '@angular/core';
import { MatSlideToggleChange } from '@angular/material/slide-toggle';
import { Router } from '@angular/router';

import { InternshipsApiService } from '../../../api-services/internships/internships-api.service';
import { GetAllInternshipsQuery } from '../../../api-services/internships/internships-api.model';

type InternshipCardVm = {
    id: number;
  title: string;
  location: string;
};

@Component({
  selector: 'app-company-internships',
  templateUrl: './company-internships.component.html',
  standalone:false,
  styleUrls: ['./company-internships.component.scss'],
})
export class CompanyInternshipsComponent implements OnInit {
  private internshipsApi = inject(InternshipsApiService);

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
          id:x.id,
          title: x.name,
          location: x.location ?? '',
        }));
      },
      error: () => {
        this.internships = [];
      },
    });
  }
private router = inject(Router);

onViewClick(id: number) {
  console.log('ID za view:', id);  // ⇓⇓⇓ OVO DODAJ
  this.router.navigate(['/company/internships', id, 'view']);
}



  setOnlyActive(event: MatSlideToggleChange): void {
    this.onlyActive = event.checked;
    this.loadInternships();
    
  }

  onCreateClick(): void {
   this.router.navigate(['/company/internships/create']);
  }
  
}
