import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { InternshipDto } from '../internships/internships-api.model';

@Injectable({
    providedIn: 'root',
})
export class FavoriteInternshipsApiService {
    private readonly baseUrl = `${environment.apiUrl}/FavoriteInternships`;
    private http = inject(HttpClient);

    list(): Observable<InternshipDto[]> {
        return this.http.get<InternshipDto[]>(this.baseUrl);
    }

    create(internshipId: number): Observable<number> {
        return this.http.post<number>(this.baseUrl, { internshipId });
    }

    delete(internshipId: number): Observable<void> {
        return this.http.delete<void>(`${this.baseUrl}/${internshipId}`);
    }
}
