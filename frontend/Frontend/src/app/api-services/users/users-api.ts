import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';

export interface UserListItem {
  id: number;
  email: string;
  userType: string;
  isEnabled: boolean;
}

export interface CreateUserCommand {
  email: string;
  password?: string;
  userType: string;
}

@Injectable({
  providedIn: 'root'
})
export class UsersApi {
  private baseUrl = `${environment.apiUrl}/users`;

  constructor(private http: HttpClient) { }

  getAll() {
    return this.http.get<UserListItem[]>(this.baseUrl);
  }

  create(command: CreateUserCommand) {
    return this.http.post<UserListItem>(this.baseUrl, command);
  }
}
