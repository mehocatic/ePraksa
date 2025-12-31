import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { GetAllInternshipsQuery, InternshipDto } from './internships-api.model';
import { buildHttpParams } from '../../core/models/build-http-params';

@Injectable({
    providedIn: 'root',
})
export class InternshipsApiService {
    private readonly baseUrl = `${environment.apiUrl}/Internships`;
    private http = inject(HttpClient);

    list(request?: GetAllInternshipsQuery): Observable<InternshipDto[]> {
        const params = request ? buildHttpParams(request as any) : undefined;
        return this.http.get<InternshipDto[]>(this.baseUrl, { params });
    }

    getById(id: number): Observable<InternshipDto> {
        return this.http.get<InternshipDto>(`${this.baseUrl}/${id}`);
    }

    delete(id: number): Observable<void> {
        return this.http.delete<void>(`${this.baseUrl}/${id}`);
    }
}
