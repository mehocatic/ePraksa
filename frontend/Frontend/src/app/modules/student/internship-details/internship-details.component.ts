import { Component, OnInit, inject } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { MatDialog } from '@angular/material/dialog';
import { InternshipDto } from '../../../api-services/internships/internships-api.model';
import { InternshipsApiService } from '../../../api-services/internships/internships-api.service';
import { FavoriteInternshipsApiService } from '../../../api-services/favorite-internships/favorite-internships-api.service';
import { ApplyModalComponent } from '../apply-modal/apply-modal.component';

@Component({
    selector: 'app-internship-details',
    standalone: false,
    templateUrl: './internship-details.component.html',
    styleUrls: ['./internship-details.component.scss']
})
export class InternshipDetailsComponent implements OnInit {
    private route = inject(ActivatedRoute);
    private router = inject(Router);
    private internshipsApi = inject(InternshipsApiService);
    private favoritesApi = inject(FavoriteInternshipsApiService);
    private dialog = inject(MatDialog);

    internship: InternshipDto | null = null;
    isLoading = true;
    isFavorite = false;

    ngOnInit(): void {
        const id = Number(this.route.snapshot.paramMap.get('id'));
        if (id) {
            this.loadInternship(id);
            this.checkIfFavorite(id);
        }
    }

    private loadInternship(id: number): void {
        this.internshipsApi.getById(id).subscribe({
            next: (data: InternshipDto) => {
                this.internship = data;
                this.isLoading = false;
            },
            error: (err: any) => {
                console.error('Error loading internship', err);
                this.isLoading = false;
                this.router.navigate(['/student/internships']);
            }
        });
    }

    private checkIfFavorite(internshipId: number): void {
        this.favoritesApi.list().subscribe({
            next: (favorites: any[]) => {
                this.isFavorite = favorites.some((f: any) => f.id === internshipId);
            },
            error: (err: any) => console.error('Error checking favorites', err)
        });
    }

    toggleFavorite(): void {
        if (!this.internship) return;

        const wasFavorite = this.isFavorite;
        this.isFavorite = !this.isFavorite;

        if (wasFavorite) {
            this.favoritesApi.delete(this.internship.id).subscribe({
                next: () => console.log('Removed from favorites'),
                error: (err: any) => {
                    console.error('Error removing favorite', err);
                    this.isFavorite = wasFavorite;
                }
            });
        } else {
            this.favoritesApi.create(this.internship.id).subscribe({
                next: () => console.log('Added to favorites'),
                error: (err: any) => {
                    console.error('Error adding favorite', err);
                    this.isFavorite = wasFavorite;
                }
            });
        }
    }

    openApplyModal(): void {
        if (!this.internship) return;

        const dialogRef = this.dialog.open(ApplyModalComponent, {
            width: '600px',
            data: this.internship
        });

        dialogRef.afterClosed().subscribe((result: any) => {
            if (result) {
                console.log('Application submitted successfully');
            }
        });
    }

    goBack(): void {
        this.router.navigate(['/student/internships']);
    }
}
