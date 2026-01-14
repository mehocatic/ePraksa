import { Component, inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { StudentProfilesApi, StudentProfileDto } from '../../../api-services/student-profiles/student-profiles-api';
import { CitiesApi, CityDto } from '../../../api-services/cities/cities-api';
import { MatSnackBar } from '@angular/material/snack-bar';
import { firstValueFrom } from 'rxjs';

@Component({
  selector: 'app-student-profile',
  standalone: false,
  templateUrl: './student-profile.component.html',
  styleUrl: './student-profile.component.scss'
})
export class StudentProfileComponent implements OnInit {
  private fb = inject(FormBuilder);
  private studentApi = inject(StudentProfilesApi);
  private citiesApi = inject(CitiesApi);
  private snackBar = inject(MatSnackBar);

  profileForm: FormGroup = this.fb.group({
    firstName: ['', [Validators.required, Validators.maxLength(100)]],
    lastName: ['', [Validators.required, Validators.maxLength(100)]],
    birthDate: [null],
    faculty: ['', [Validators.maxLength(200)]],
    cityId: [null],
    technologies: ['', [Validators.maxLength(500)]]
  });

  profile?: StudentProfileDto;
  cities: CityDto[] = [];
  isSaving = false;
  isUploading = false;
  isDragging = false;

  predefinedTechnologies: string[] = [
    'SQL', 'Angular', 'NEXT.JS', 'Webflow', 'Wordpress', 'PHP', 'Java',
    'C#', 'React', 'JavaScript', 'TypeScript', 'Python', 'Node.js', 'Git', 'Docker'
  ];
  otherTechInput: string = '';

  async ngOnInit() {
    await this.loadData();
  }

  async loadData() {
    try {
      const [profile, cities] = await Promise.all([
        firstValueFrom(this.studentApi.getCurrent()),
        firstValueFrom(this.citiesApi.list())
      ]);

      this.profile = profile;
      this.cities = cities;

      this.profileForm.patchValue({
        firstName: profile.firstName,
        lastName: profile.lastName,
        birthDate: profile.birthDate,
        faculty: profile.faculty,
        cityId: profile.cityId,
        technologies: profile.technologies?.join(', ') || ''
      });
    } catch (error) {
      this.snackBar.open('STUDENT_PROFILE.ERROR_LOAD', 'Zatvori', { duration: 3000 });
    }
  }

  isTechSelected(tech: string): boolean {
    const currentTechs = this.getSelectedTechs();
    return currentTechs.some(t => t.toLowerCase() === tech.toLowerCase());
  }

  private getSelectedTechs(): string[] {
    const val = this.profileForm.get('technologies')?.value || '';
    return val.split(',').map((t: string) => t.trim()).filter((t: string) => t.length > 0);
  }

  getManualTechs(): string[] {
    const allTechs = this.getSelectedTechs();
    return allTechs.filter(t => !this.predefinedTechnologies.map(p => p.toLowerCase()).includes(t.toLowerCase()));
  }

  async toggleTechnology(tech: string) {
    const techs = this.getSelectedTechs();
    const index = techs.findIndex(t => t.toLowerCase() === tech.toLowerCase());

    if (index >= 0) {
      techs.splice(index, 1);
    } else {
      techs.push(tech);
    }

    this.profileForm.patchValue({ technologies: techs.join(', ') });
    await this.save();
  }

  async addOtherTech() {
    const name = this.otherTechInput.trim();
    if (!name) return;

    const techs = this.getSelectedTechs();
    if (!techs.some(t => t.toLowerCase() === name.toLowerCase())) {
      techs.push(name);
      this.profileForm.patchValue({ technologies: techs.join(', ') });
      this.otherTechInput = '';
      await this.save();
    } else {
      this.otherTechInput = '';
    }
  }

  async removeOtherTech(tech: string) {
    const techs = this.getSelectedTechs();
    const index = techs.findIndex(t => t.toLowerCase() === tech.toLowerCase());
    if (index >= 0) {
      techs.splice(index, 1);
      this.profileForm.patchValue({ technologies: techs.join(', ') });
      await this.save();
    }
  }

  async save() {
    console.log('Attempting to save profile...', this.profileForm.value);
    if (this.profileForm.invalid) {
      console.warn('Form is invalid:', this.profileForm.errors);
      return;
    }
    if (!this.profile) {
      console.error('No profile loaded to update.');
      return;
    }

    this.isSaving = true;
    try {
      const command = {
        ...this.profileForm.value,
        id: this.profile.id
      };
      console.log('Sending update command to API:', command);
      const result = await firstValueFrom(this.studentApi.update(this.profile.id, command));
      this.profile = result;

      // Update form with clean values from backend
      this.profileForm.patchValue({
        technologies: result.technologies?.join(', ') || ''
      }, { emitEvent: false });

      this.snackBar.open('STUDENT_PROFILE.SUCCESS_UPDATE', 'OK', { duration: 3000 });
    } catch (error) {
      console.error('Error saving profile changes:', error);
      this.snackBar.open('STUDENT_PROFILE.ERROR_UPDATE', 'Zatvori', { duration: 3000 });
    } finally {
      this.isSaving = false;
    }
  }

  onDragOver(event: DragEvent) {
    event.preventDefault();
    event.stopPropagation();
    this.isDragging = true;
  }

  onDragLeave(event: DragEvent) {
    event.preventDefault();
    event.stopPropagation();
    this.isDragging = false;
  }

  onDrop(event: DragEvent) {
    event.preventDefault();
    event.stopPropagation();
    this.isDragging = false;

    const files = event.dataTransfer?.files;
    if (files && files.length > 0) {
      this.handleFile(files[0]);
    }
  }

  async onFileSelected(event: any) {
    const file: File = event.target.files[0];
    if (file) {
      this.handleFile(file);
    }
  }

  private async handleFile(file: File) {
    if (file.type !== 'application/pdf') {
      this.snackBar.open('STUDENT_PROFILE.ERROR_CV_TYPE', 'Zatvori', { duration: 3000 });
      return;
    }

    if (file.size > 5 * 1024 * 1024) {
      this.snackBar.open('STUDENT_PROFILE.ERROR_CV_SIZE', 'Zatvori', { duration: 3000 });
      return;
    }

    this.isUploading = true;
    try {
      const result = await firstValueFrom(this.studentApi.uploadCv(file));
      this.profile = result;
      this.snackBar.open('STUDENT_PROFILE.SUCCESS_CV', 'OK', { duration: 3000 });
    } catch (error) {
      this.snackBar.open('STUDENT_PROFILE.ERROR_CV', 'Zatvori', { duration: 3000 });
    } finally {
      this.isUploading = false;
    }
  }

  getCvFileName(): string {
    if (this.profile?.cvFileName) return this.profile.cvFileName;
    if (!this.profile?.cvFilePath) return '';
    const parts = this.profile.cvFilePath.split('/');
    return parts[parts.length - 1] || 'CV.pdf';
  }

  async downloadCv(event?: MouseEvent) {
    if (event) {
      event.preventDefault();
      event.stopPropagation();
    }
    if (!this.profile?.cvFilePath) return;

    try {
      const blob = await firstValueFrom(this.studentApi.downloadCv());
      const url = window.URL.createObjectURL(blob);
      const a = document.createElement('a');
      a.href = url;
      a.download = `CV_${this.profile.firstName}_${this.profile.lastName}.pdf`;
      document.body.appendChild(a);
      a.click();
      document.body.removeChild(a);
      window.URL.revokeObjectURL(url);
    } catch (error) {
      this.snackBar.open('Greška pri preuzimanju CV-a.', 'Zatvori', { duration: 3000 });
    }
  }
}
