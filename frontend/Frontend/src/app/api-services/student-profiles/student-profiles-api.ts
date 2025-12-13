import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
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
    firstName: string;
    lastName: string;
    // add other properties if needed for response
}

@Injectable({
    providedIn: 'root'
})
export class StudentProfilesApi {
    private baseUrl = `${environment.apiUrl}/StudentProfiles`;

    constructor(private http: HttpClient) { }

    create(command: CreateStudentProfileCommand) {
        return this.http.post<StudentProfileDto>(this.baseUrl, command);
    }
}
