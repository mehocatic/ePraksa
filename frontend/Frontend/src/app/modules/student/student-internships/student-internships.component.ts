import { Component, OnInit, inject } from '@angular/core';
import { FormBuilder, FormGroup } from '@angular/forms';
import { Router } from '@angular/router';
import { MatDialog } from '@angular/material/dialog';
import { trigger, transition, style, animate, query, stagger } from '@angular/animations';
import { Observable } from 'rxjs';
import { BaseListPagedComponent } from '../../../core/components/base-classes/base-list-paged-component';
import { InternshipDto, GetAllInternshipsQuery } from '../../../api-services/internships/internships-api.model';
import { InternshipsApiService } from '../../../api-services/internships/internships-api.service';
import { CompanyProfilesApi, CompanyProfileDto } from '../../../api-services/company-profiles/company-profiles-api';
import { FavoriteInternshipsApiService } from '../../../api-services/favorite-internships/favorite-internships-api.service';
import { ApplyModalComponent } from '../apply-modal/apply-modal.component';

@Component({
  selector: 'app-student-internships',
  standalone: false,
  templateUrl: './student-internships.component.html',
  styleUrls: ['./student-internships.component.scss'],
  animations: [
    trigger('fadeIn', [
      transition(':enter', [
        style({ opacity: 0 }),
        animate('300ms ease-out', style({ opacity: 1 }))
      ])
    ]),
    trigger('cardAnimation', [
      transition(':enter', [
        style({ opacity: 0, transform: 'translateY(20px)' }),
        animate('400ms cubic-bezier(0.4, 0, 0.2, 1)', style({ opacity: 1, transform: 'translateY(0)' }))
      ])
    ])
  ]
})
export class StudentInternshipsComponent extends BaseListPagedComponent<InternshipDto, GetAllInternshipsQuery> implements OnInit {
  private api = inject(InternshipsApiService);
  private companyApi = inject(CompanyProfilesApi);
  private favoritesApi = inject(FavoriteInternshipsApiService);
  private fb = inject(FormBuilder);
  private dialog = inject(MatDialog);
  private router = inject(Router);

  filterForm!: FormGroup;
  companies: CompanyProfileDto[] = [];
  favoriteInternshipIds: Set<number> = new Set();

  constructor() {
    super();
    this.request = new GetAllInternshipsQuery();
    this.request.paging.pageSize = 6; // 6 items per page
    this.request.onlyActive = true; // Students see active only by default
  }

  ngOnInit(): void {
    this.initFilterForm();
    this.loadCompanies();
    this.loadFavorites();
    this.loadData();
  }

  private initFilterForm() {
    this.filterForm = this.fb.group({
      searchTerm: [''],
      location: [''],
      durationMin: [null],
      companyId: [null],
      onlyActive: [true]
    });
  }

  private loadCompanies() {
    this.companyApi.list().subscribe({
      next: (data: CompanyProfileDto[]) => this.companies = data,
      error: (err: any) => console.error('Error loading companies', err)
    });
  }

  private loadFavorites() {
    this.favoritesApi.list().subscribe({
      next: (data: any[]) => {
        this.favoriteInternshipIds = new Set(data.map((x: any) => x.id));
      },
      error: (err: any) => console.error('Error loading favorites', err)
    });
  }

  protected override loadPagedData(): void {
    this.startLoading();

    // Sync filter
    this.request.searchTerm = this.filterForm.value.searchTerm || undefined;
    this.request.location = this.filterForm.value.location || undefined;
    this.request.durationMin = this.filterForm.value.durationMin || undefined;
    this.request.companyId = this.filterForm.value.companyId || undefined;
    // We stick to onlyActive=true usually for students, but if the form allows it:
    this.request.onlyActive = this.filterForm.value.onlyActive;

    this.api.list(this.request).subscribe({
      next: (result: any) => {
        this.handlePageResult(result);
        this.stopLoading();
      },
      error: (err: any) => this.stopLoading(err.message)
    });
  }

  onSearch() {
    this.request.paging.page = 1;
    this.loadData();
  }

  onReset() {
    this.filterForm.reset({ onlyActive: true });
    this.request.paging.page = 1;
    this.loadData();
  }

  isFavorite(internshipId: number): boolean {
    return this.favoriteInternshipIds.has(internshipId);
  }

  toggleFavorite(internship: InternshipDto, event: Event) {
    event.stopPropagation(); // Prevent card click
    const id = internship.id;
    const wasFavorite = this.isFavorite(id);

    // Optimistic Update: Update UI immediately
    if (wasFavorite) {
      this.favoriteInternshipIds.delete(id);
    } else {
      this.favoriteInternshipIds.add(id);
    }

    const action$: Observable<any> = wasFavorite
      ? this.favoritesApi.delete(id)
      : this.favoritesApi.create(id);

    action$.subscribe({
      next: () => {
        console.log(wasFavorite ? 'Removed from favorites' : 'Added to favorites');
      },
      error: (err: any) => {
        // Revert on error
        console.error('Error updating favorite', err);
        if (wasFavorite) {
          this.favoriteInternshipIds.add(id);
        } else {
          this.favoriteInternshipIds.delete(id);
        }
      }
    });
  }

  apply(internship: InternshipDto, event?: Event) {
    if (event) event.stopPropagation();

    const dialogRef = this.dialog.open(ApplyModalComponent, {
      width: '100%',
      maxWidth: '440px',
      data: {
        internship: internship
      }
    });

    dialogRef.afterClosed().subscribe((result: any) => {
      if (result) {
        console.log('Application submitted successfully');
      }
    });
  }

  viewDetails(internship: InternshipDto) {
    this.router.navigate(['/student/internships', internship.id]);
  }
}
