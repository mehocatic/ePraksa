import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';

export interface CityDto {
    id: number;
    name: string;
}

@Injectable({
    providedIn: 'root'
})
export class CitiesApi {
    private baseUrl = `${environment.apiUrl}/cities`;

    constructor(private http: HttpClient) { }

    list() {
        return this.http.get<CityDto[]>(this.baseUrl);
    }
}
