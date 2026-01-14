import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface CreateStudentProfileCommand {
    userId: number;
    firstName: string;
    lastName: string;
    birthDate?: string; // ISO string
    faculty?: string;
    cityId?: number;
}

export interface StudentProfileDto {
    id: number;
    userId: number;
    firstName: string;
    lastName: string;
    birthDate?: string;
    faculty?: string;
    cityId?: number;
    technologies: string[];
    cvFilePath?: string;
    cvFileName?: string;
    cvUploadDate?: string;
}

@Injectable({
    providedIn: 'root'
})
export class StudentProfilesApi {
    private baseUrl = `${environment.apiUrl}/StudentProfiles`;
    private http = inject(HttpClient);

    list(): Observable<StudentProfileDto[]> {
        return this.http.get<StudentProfileDto[]>(this.baseUrl);
    }

    getCurrent(): Observable<StudentProfileDto> {
        return this.http.get<StudentProfileDto>(`${this.baseUrl}/current`);
    }

    getById(id: number): Observable<StudentProfileDto> {
        return this.http.get<StudentProfileDto>(`${this.baseUrl}/${id}`);
    }

    create(command: CreateStudentProfileCommand): Observable<StudentProfileDto> {
        return this.http.post<StudentProfileDto>(this.baseUrl, command);
    }

    update(id: number, command: any): Observable<StudentProfileDto> {
        return this.http.put<StudentProfileDto>(`${this.baseUrl}/${id}`, command);
    }

    delete(id: number): Observable<void> {
        return this.http.delete<void>(`${this.baseUrl}/${id}`);
    }

    uploadCv(file: File): Observable<StudentProfileDto> {
        const formData = new FormData();
        formData.append('file', file);
        return this.http.post<StudentProfileDto>(`${this.baseUrl}/current/cv`, formData);
    }

    downloadCv(): Observable<Blob> {
        return this.http.get(`${this.baseUrl}/current/cv`, { responseType: 'blob' });
    }
}
