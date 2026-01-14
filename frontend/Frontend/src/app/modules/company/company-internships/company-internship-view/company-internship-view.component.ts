import { Component, inject } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { switchMap } from 'rxjs/operators';
import { InternshipsApiService } from '../../../../api-services/internships/internships-api.service';

@Component({
  selector: 'app-company-internship-view',
  templateUrl: './company-internship-view.component.html',
  standalone: false,
     
})
export class CompanyInternshipViewComponent {
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private api = inject(InternshipsApiService);

  internship$ = this.route.paramMap.pipe(
    switchMap(pm => this.api.getById(Number(pm.get('id'))))
  );

  back() {
    this.router.navigate(['/company/internships']);
  }
}
