import { Component } from '@angular/core';

@Component({
    selector: 'app-student-profile',
    standalone: false,
    template: `
    <div class="p-6">
      <h1 class="text-2xl font-bold mb-4 text-white">My Profile</h1>
      <p class="text-gray-400">Izrada u toku...
  `,
    styles: [`
    :host { display: block; }
  `]
})
export class StudentProfileComponent { }
