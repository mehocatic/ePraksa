import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { CreateStudentInternshipCommand, StudentInternshipDto } from './student-internships-api.model';

@Injectable({
    providedIn: 'root',
})
export class StudentInternshipsApiService {
    private readonly baseUrl = `${environment.apiUrl}/StudentInternships`;
    private http = inject(HttpClient);

    create(command: CreateStudentInternshipCommand): Observable<number> {
        return this.http.post<number>(this.baseUrl, command);
    }

    list(): Observable<StudentInternshipDto[]> {
        return this.http.get<StudentInternshipDto[]>(this.baseUrl);
    }

    update(id: number, command: any): Observable<void> {
        return this.http.put<void>(`${this.baseUrl}/${id}`, command);
    }

    delete(id: number): Observable<void> {
        return this.http.delete<void>(`${this.baseUrl}/${id}`);
    }
}
