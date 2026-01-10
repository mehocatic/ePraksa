import { Component, OnInit, inject } from '@angular/core';
import { trigger, transition, style, animate, query, stagger } from '@angular/animations';
import { InternshipDto } from '../../../api-services/internships/internships-api.model';
import { FavoriteInternshipsApiService } from '../../../api-services/favorite-internships/favorite-internships-api.service';
import { DialogHelperService } from '../../../modules/shared/services/dialog-helper.service';
import { DialogButton } from '../../../modules/shared/models/dialog-config.model';

@Component({
    selector: 'app-student-favorites',
    standalone: false,
    templateUrl: './student-favorites.component.html',
    styleUrls: ['./student-favorites.component.scss'],
    animations: [
        trigger('fadeIn', [
            transition(':enter', [
                style({ opacity: 0 }),
                animate('300ms ease-out', style({ opacity: 1 }))
            ])
        ]),
        trigger('listAnimation', [
            transition('* => *', [ // trigger when list changes
                query(':enter', [
                    style({ opacity: 0, transform: 'translateY(20px)' }),
                    stagger(100, [
                        animate('400ms cubic-bezier(0.4, 0, 0.2, 1)', style({ opacity: 1, transform: 'translateY(0)' }))
                    ])
                ], { optional: true })
            ])
        ])
    ]
})
export class StudentFavoritesComponent implements OnInit {
    private favoritesApi = inject(FavoriteInternshipsApiService);
    private dialogHelper = inject(DialogHelperService);

    favorites: InternshipDto[] = [];
    isLoading = false;

    ngOnInit(): void {
        this.loadFavorites();
    }

    loadFavorites() {
        this.isLoading = true;
        this.favoritesApi.list().subscribe({
            next: (data) => {
                this.favorites = data;
                this.isLoading = false;
            },
            error: (err) => {
                console.error('Error loading favorites', err);
                this.isLoading = false;
            }
        });
    }

    confirmRemove(internship: InternshipDto) {
        // any cast to avoid strict type issues with DialogResult
        this.dialogHelper.confirmDelete(internship.name).subscribe((result: any) => {
            if (result && result.button === 'delete') {
                this.removeFavorite(internship.id);
            }
        });
    }

    private removeFavorite(id: number) {
        // Optimistic update
        const previousFavorites = [...this.favorites];
        this.favorites = this.favorites.filter(f => f.id !== id);

        this.favoritesApi.delete(id).subscribe({
            next: () => {
                // Success
            },
            error: (err) => {
                console.error('Error removing favorite', err);
                // Revert
                this.favorites = previousFavorites;
                this.dialogHelper.showError('COMMON.ERROR', 'favorites.create_error');
            }
        });
    }
}
