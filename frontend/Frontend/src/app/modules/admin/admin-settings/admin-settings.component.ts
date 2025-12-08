import { Component, OnInit } from '@angular/core';
import { UsersApi, UserListItem } from '../../../api-services/users/users-api';

@Component({
  selector: 'app-admin-settings',
  standalone: false,
  templateUrl: './admin-settings.component.html',
  styleUrl: './admin-settings.component.scss',
})
export class AdminSettingsComponent implements OnInit {

  users: UserListItem[] = [];
  isLoading = false;

  constructor(private usersApi: UsersApi) {}

  ngOnInit(): void {
    this.isLoading = true;
    this.usersApi.getAll().subscribe({
      next: data => {
        this.users = data;
        this.isLoading = false;
      },
      error: err => {
        console.error('Get users error', err);
        this.isLoading = false;
      }
    });
  }
}
