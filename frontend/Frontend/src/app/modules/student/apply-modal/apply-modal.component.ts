import { Component, Inject, inject } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';
import { InternshipDto } from '../../../api-services/internships/internships-api.model';
import { StudentInternshipsApiService } from '../../../api-services/student-internships/student-internships-api.service';

@Component({
    selector: 'app-apply-modal',
    standalone: false,
    templateUrl: './apply-modal.component.html',
    styleUrls: ['./apply-modal.component.scss']
})
export class ApplyModalComponent {
    private fb = inject(FormBuilder);
    private applicationsApi = inject(StudentInternshipsApiService);
    private snackBar = inject(MatSnackBar);

    applyForm: FormGroup;
    isSubmitting = false;

    constructor(
        public dialogRef: MatDialogRef<ApplyModalComponent>,
        @Inject(MAT_DIALOG_DATA) public data: { internship: InternshipDto, isEdit?: boolean, applicationId?: number, initialMotivationLetter?: string }
    ) {
        this.applyForm = this.fb.group({
            motivationLetter: [this.data.isEdit ? (this.data.initialMotivationLetter || '') : '', [
                Validators.required,
                Validators.minLength(10),
                Validators.maxLength(2000)
            ]]
        });
    }

    get motivationLetter() {
        return this.applyForm.get('motivationLetter');
    }

    get characterCount(): number {
        return this.motivationLetter?.value?.length || 0;
    }

    onCancel(): void {
        this.dialogRef.close(false);
    }

    onSubmit(): void {
        if (this.applyForm.invalid || this.isSubmitting) return;

        if (this.data.isEdit) {
            const updateCommand = {
                id: this.data.applicationId,
                motivationLetter: this.applyForm.value.motivationLetter
            };

            this.applicationsApi.update(this.data.applicationId!, updateCommand).subscribe({
                next: () => {
                    this.snackBar.open('Application updated successfully!', 'Close', { duration: 3000 });
                    this.dialogRef.close(true);
                },
                error: (err: any) => {
                    this.isSubmitting = false;
                    const message = err.error?.message || err.message || 'Failed to update application';
                    this.snackBar.open(message, 'Close', { duration: 5000 });
                }
            });
        } else {
            const command = {
                internshipId: this.data.internship.id,
                motivationLetter: this.applyForm.value.motivationLetter
            };

            this.applicationsApi.create(command).subscribe({
                next: () => {
                    this.snackBar.open('Application submitted successfully!', 'Close', { duration: 3000 });
                    this.dialogRef.close(true);
                },
                error: (err: any) => {
                    this.isSubmitting = false;
                    const message = err.error?.message || err.message || 'Failed to submit application';
                    this.snackBar.open(message, 'Close', { duration: 5000 });
                }
            });
        }
    }
}
