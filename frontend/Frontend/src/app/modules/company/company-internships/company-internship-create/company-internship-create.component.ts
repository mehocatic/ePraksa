import { Component, inject } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { Router } from '@angular/router';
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
export class CompanyInternshipCreateComponent {
  private fb = inject(FormBuilder);
  private router = inject(Router);
  private internshipsApi = inject(InternshipsApiService);

  saving = false;

  form = this.fb.group({
    name: ['', [Validators.required, Validators.maxLength(100)]],
    description: ['', [Validators.required, Validators.maxLength(2000)]],
    durationMonths: [1, [Validators.required, Validators.min(1), Validators.max(60)]],
    location: ['', [Validators.required, Validators.maxLength(120)]],
    isActive: [true, [Validators.required]],
  });

  submit(): void {
    if (this.form.invalid || this.saving) {
      this.form.markAllAsTouched();
      return;
    }

    const v = this.form.getRawValue();

    const payload: CreateInternshipPayload = {
      name: v.name ?? '',
      description: v.description ?? '',
      durationMonths: Number(v.durationMonths ?? 1),
      location: v.location ?? '',
      isActive: !!v.isActive,
    };

    this.saving = true;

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

  cancel(): void {
    this.router.navigate(['/company/internships']);
  }
}
