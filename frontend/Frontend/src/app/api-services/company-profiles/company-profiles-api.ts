import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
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
}

@Injectable({
    providedIn: 'root'
})
export class CompanyProfilesApi {
    private baseUrl = `${environment.apiUrl}/CompanyProfiles`;

    constructor(private http: HttpClient) { }

    create(command: CreateCompanyProfileCommand) {
        return this.http.post<CompanyProfileDto>(this.baseUrl, command);
    }
}
