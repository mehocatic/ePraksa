import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';

export interface UserListItem {
  id: number;
  email: string;
  userType: string;
  isEnabled: boolean;
}

@Injectable({
  providedIn: 'root'
})
export class UsersApi {
  private baseUrl = `${environment.apiUrl}/users`;

  constructor(private http: HttpClient) {}

  getAll() {
    return this.http.get<UserListItem[]>(this.baseUrl);
  }
}
