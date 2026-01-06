import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { GetAllInternshipsQuery, InternshipDto, GetAllInternshipsResponse } from './internships-api.model';
import { buildHttpParams } from '../../core/models/build-http-params';
import { PageResult } from '../../core/models/paging/page-result';

@Injectable({
    providedIn: 'root',
})
export class InternshipsApiService {
    private readonly baseUrl = `${environment.apiUrl}/Internships`;
    private http = inject(HttpClient);

    list(request?: GetAllInternshipsQuery): Observable<PageResult<InternshipDto>> {
        const params = request ? buildHttpParams(request as any) : undefined;
        return this.http.get<PageResult<InternshipDto>>(this.baseUrl, { params });
    }

    getById(id: number): Observable<InternshipDto> {
        return this.http.get<InternshipDto>(`${this.baseUrl}/${id}`);
    }

    create(command: any): Observable<number> {
        return this.http.post<number>(this.baseUrl, command);
    }

    update(id: number, command: any): Observable<void> {
        return this.http.put<void>(`${this.baseUrl}/${id}`, command);
    }

    delete(id: number): Observable<void> {
        return this.http.delete<void>(`${this.baseUrl}/${id}`);
    }
}
