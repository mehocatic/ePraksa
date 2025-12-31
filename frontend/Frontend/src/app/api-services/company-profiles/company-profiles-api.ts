import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface CreateCompanyProfileCommand {
    userId: number;
    name: string;
    description?: string;
    website?: string;
    cityId?: number;
}

export interface CompanyProfileDto {
    id: number;
    name: string;
    description?: string;
    website?: string;
    cityId?: number;
    cityName?: string;
    userId: number;
    userEmail: string;
}

@Injectable({
    providedIn: 'root'
})
export class CompanyProfilesApi {
    private baseUrl = `${environment.apiUrl}/CompanyProfiles`;
    private http = inject(HttpClient);

    list(): Observable<CompanyProfileDto[]> {
        return this.http.get<CompanyProfileDto[]>(this.baseUrl);
    }

    getById(id: number): Observable<CompanyProfileDto> {
        return this.http.get<CompanyProfileDto>(`${this.baseUrl}/${id}`);
    }

    create(command: CreateCompanyProfileCommand): Observable<CompanyProfileDto> {
        return this.http.post<CompanyProfileDto>(this.baseUrl, command);
    }

    delete(id: number): Observable<void> {
        return this.http.delete<void>(`${this.baseUrl}/${id}`);
    }
}
