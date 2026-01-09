import { Component, OnInit, inject } from '@angular/core';
import { FormBuilder, FormGroup } from '@angular/forms';
import { trigger, transition, style, animate, query, stagger } from '@angular/animations';
import { BaseListPagedComponent } from '../../../core/components/base-classes/base-list-paged-component';
import { InternshipDto, GetAllInternshipsQuery } from '../../../api-services/internships/internships-api.model';
import { InternshipsApiService } from '../../../api-services/internships/internships-api.service';
import { CompanyProfilesApi, CompanyProfileDto } from '../../../api-services/company-profiles/company-profiles-api';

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
  private fb = inject(FormBuilder);

  filterForm!: FormGroup;
  companies: CompanyProfileDto[] = [];

  constructor() {
    super();
    this.request = new GetAllInternshipsQuery();
    this.request.paging.pageSize = 6; // 6 items per page
    this.request.onlyActive = true; // Students see active only by default
  }

  ngOnInit(): void {
    this.initFilterForm();
    this.loadCompanies();
    this.loadData();
  }

  private initFilterForm() {
    this.filterForm = this.fb.group({
      searchTerm: [''],
      location: [''],
      durationMin: [null],
      companyId: [null],
      onlyActive: [true] // Included in filter to allow checking inactive if needed, or just strict param
    });
  }

  private loadCompanies() {
    this.companyApi.list().subscribe({
      next: (data) => this.companies = data,
      error: (err) => console.error('Error loading companies', err)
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
      next: (result) => {
        this.handlePageResult(result);
        this.stopLoading();
      },
      error: (err) => this.stopLoading(err.message)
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

  // Placeholder for future implementation
  apply(internship: InternshipDto) {
    console.log('Applying for:', internship);
    // TODO: Navigate to application form or open dialog
  }
}
