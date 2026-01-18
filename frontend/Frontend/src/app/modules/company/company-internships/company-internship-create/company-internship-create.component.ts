import { Component, OnInit, inject } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { finalize } from 'rxjs/operators';

import { InternshipsApiService } from '../../../../api-services/internships/internships-api.service';

type CreateInternshipPayload = {
  name: string;
  description: string;
  durationMonths: number;
  location: string;
  isActive: boolean;
};

@Component({
  selector: 'app-company-internship-create',
  templateUrl: './company-internship-create.component.html',
  standalone: false,
  styleUrls: ['./company-internship-create.component.scss'],
})
export class CompanyInternshipCreateComponent implements OnInit {
  private fb = inject(FormBuilder);
  private router = inject(Router);
  private route = inject(ActivatedRoute);
  private internshipsApi = inject(InternshipsApiService);

  saving = false;
  internshipId: number | null = null;
  isEditMode = false;

  form = this.fb.group({
    name: ['', [Validators.required, Validators.maxLength(100)]],
    description: ['', [Validators.required, Validators.maxLength(2000)]],
    durationMonths: [1, [Validators.required, Validators.min(1), Validators.max(60)]],
    location: ['', [Validators.required, Validators.maxLength(120)]],
    isActive: [true, [Validators.required]],
  });

  ngOnInit(): void {
    const idParam = this.route.snapshot.paramMap.get('id');
    if (idParam) {
      this.internshipId = Number(idParam);
      this.isEditMode = true;
      this.loadInternship(this.internshipId);
    }
  }

  private loadInternship(id: number): void {
    this.internshipsApi.getById(id).subscribe({
      next: (data) => {
        this.form.patchValue({
          name: data.name,
          description: data.description,
          durationMonths: data.durationMonths,
          location: data.location,
          isActive: data.isActive,
        });
      },
      error: (err) => {
        console.error('Failed to load internship:', err);
      }
    });
  }

  submit(): void {
    if (this.form.invalid || this.saving) {
      this.form.markAllAsTouched();
      return;
    }

    const v = this.form.getRawValue();

    const payload: any = {
      name: v.name ?? '',
      description: v.description ?? '',
      durationMonths: Number(v.durationMonths ?? 1),
      location: v.location ?? '',
      isActive: !!v.isActive,
      technologyIds: [], // Not yet fully implemented in UI, but expected by backend
    };

    this.saving = true;

    if (this.isEditMode && this.internshipId) {
      payload.id = this.internshipId;
      this.internshipsApi.update(this.internshipId, payload)
        .pipe(finalize(() => (this.saving = false)))
        .subscribe({
          next: () => {
            console.log('Updated internship');
            this.router.navigate(['/company/internships']);
          },
          error: (err) => {
            console.error('Update internship failed:', err);
          }
        });
    } else {
      this.internshipsApi.create(payload)
        .pipe(finalize(() => (this.saving = false)))
        .subscribe({
          next: (newId) => {
            console.log('Created internship id:', newId);
            this.router.navigate(['/company/internships']);
          },
          error: (err) => {
            console.error('Create internship failed:', err);
          }
        });
    }
  }

  cancel(): void {
    this.router.navigate(['/company/internships']);
  }
}
