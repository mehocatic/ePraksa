import { Component, inject } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { AuthFacadeService } from '../../../core/services/auth/auth-facade.service';


@Component({
    selector: 'app-company-layout',
    standalone: false,
    templateUrl: './company-layout.component.html',
    styleUrl: './company-layout.component.scss'
})
export class CompanyLayoutComponent {
    private translate = inject(TranslateService);
    auth = inject(AuthFacadeService);


    currentLang: string;


    languages = [
        { code: 'bs', name: 'Bosanski', flag: '🇧🇦' },
        { code: 'en', name: 'English', flag: '🇬🇧' }
    ];


    constructor() {
        this.currentLang = this.translate.currentLang || 'bs';
    }


    switchLanguage(langCode: string): void {
        this.currentLang = langCode;
        this.translate.use(langCode);
        localStorage.setItem('language', langCode);
    }


    getCurrentLanguage() {
        return this.languages.find(lang => lang.code === this.currentLang);
    }
}
