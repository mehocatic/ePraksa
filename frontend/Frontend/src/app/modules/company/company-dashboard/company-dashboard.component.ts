import { Component, OnInit } from '@angular/core';
import { CdkDragDrop, moveItemInArray } from '@angular/cdk/drag-drop';

type WidgetKey = 'stats' | 'activeInternships' ;

type Widget = {
  key: WidgetKey;
  titleKey: string;
};

type DashboardPrefs = {
  accent: string;
  bigTitles: boolean;
};


type DashThemeKey = 'sand' | 'blue' | 'green' | 'purple' | 'red';

const LS_WIDGETS_KEY = 'company.dashboard.widgets.v1';
const LS_PREFS_KEY = 'company.dashboard.prefs.v1';
const LS_THEME_KEY = 'company.dashboard.theme.v1';

@Component({
  selector: 'app-company-dashboard',
  standalone: false,
  templateUrl: './company-dashboard.component.html',
  styleUrls: ['./company-dashboard.component.scss'],
})
export class CompanyDashboardComponent implements OnInit {
  editMode = false;

  demoInternships = [
    { title: 'Backend Developer Intern', location: 'Mostar', applications: 0 },
    { title: 'Backend Developer Intern', location: 'Sarajevo', applications: 0 },
    { title: 'Software Test Intern', location: 'Remote', applications: 0 },
    { title: 'Frontend Developer Intern', location: 'Mostar', applications: 0 },
  ];

  allWidgets: Widget[] = [
    { key: 'stats', titleKey: 'COMPANY_DASHBOARD.WIDGETS.STATS_TITLE' },
    { key: 'activeInternships', titleKey: 'COMPANY_DASHBOARD.WIDGETS.ACTIVE_INTERNSHIPS_TITLE' }
    
  ];

widgets: Widget[] = [
  { key: 'stats', titleKey: 'COMPANY_DASHBOARD.WIDGETS.STATS_TITLE' },
  { key: 'activeInternships', titleKey: 'COMPANY_DASHBOARD.WIDGETS.ACTIVE_INTERNSHIPS_TITLE' },
 
];


  prefs: DashboardPrefs = {
    accent: '#f5d28a',
    bigTitles: true,
  };

themes: { key: DashThemeKey; accent: string; surface: string }[] = [
  { key: 'sand',   accent: '#f5d28a', surface: 'rgba(255,255,255,0.04)' },
  { key: 'blue',   accent: '#4f8cff', surface: 'rgba(79,140,255,0.10)' },
  { key: 'green',  accent: '#45d08a', surface: 'rgba(69,208,138,0.10)' },
  { key: 'purple', accent: '#a78bfa', surface: 'rgba(167,139,250,0.10)' },
  { key: 'red',    accent: '#fb7185', surface: 'rgba(251,113,133,0.10)' }
];

  selectedTheme: DashThemeKey = 'sand';

  ngOnInit(): void {
   
    this.loadState();
    this.loadTheme();
    this.applyPrefs();
  }

  toggleEditMode(): void {
    this.editMode = !this.editMode;
    if (!this.editMode) this.saveState();
  }

  drop(event: CdkDragDrop<Widget[]>): void {
    if (!this.editMode) return;
    moveItemInArray(this.widgets, event.previousIndex, event.currentIndex);
    this.saveState();
  }

  removeWidget(key: WidgetKey): void {
    this.widgets = this.widgets.filter(w => w.key !== key);
    this.saveState();
  }

  addWidget(key: WidgetKey): void {
    if (this.widgets.some(w => w.key === key)) return;
    const w = this.allWidgets.find(x => x.key === key);
    if (!w) return;
    this.widgets = [...this.widgets, w];
    this.saveState();
  }

  availableWidgetsToAdd(): { key: WidgetKey; labelKey: string }[] {
    return this.allWidgets
      .filter(w => !this.widgets.some(x => x.key === w.key))
      .map(w => ({ key: w.key, labelKey: w.titleKey }));
  }

  resetLayout(): void {
    this.widgets = [
      { key: 'stats', titleKey: 'COMPANY_DASHBOARD.WIDGETS.STATS_TITLE' },
      { key: 'activeInternships', titleKey: 'COMPANY_DASHBOARD.WIDGETS.ACTIVE_INTERNSHIPS_TITLE' },
    ];

   
    this.prefs = { accent: '#f5d28a', bigTitles: true };
    this.setTheme('sand');

    this.applyPrefs();
    this.saveState();
  }

  setBigTitles(value: boolean): void {
    this.prefs.bigTitles = value;
    this.applyPrefs();
    this.saveState();
  }

setTheme(key: DashThemeKey): void {
  this.selectedTheme = key;

  const theme = this.themes.find(t => t.key === key);
  if (!theme) return;

 
  this.prefs.accent = theme.accent;

  
  document.documentElement.style.setProperty('--dash-accent', theme.accent);   // [web:143]
  document.documentElement.style.setProperty('--dash-surface', theme.surface); // [web:143]

  localStorage.setItem(LS_THEME_KEY, key);
  this.saveState();
}


  private loadTheme(): void {
    const saved = localStorage.getItem(LS_THEME_KEY) as DashThemeKey | null;
    const key = saved && this.themes.some(t => t.key === saved) ? saved : 'sand';
    this.selectedTheme = key;

  const theme = this.themes.find(t => t.key === key);
if (theme) {
  this.prefs.accent = theme.accent;
  document.documentElement.style.setProperty('--dash-accent', theme.accent);
  document.documentElement.style.setProperty('--dash-surface', theme.surface);
}

  }

  private applyPrefs(): void {
    const root = document.documentElement;
    root.style.setProperty('--dash-accent', this.prefs.accent);
    root.style.setProperty('--dash-title-size', this.prefs.bigTitles ? '28px' : '22px');
  }

  private saveState(): void {
    localStorage.setItem(LS_WIDGETS_KEY, JSON.stringify(this.widgets.map(w => w.key)));
    localStorage.setItem(LS_PREFS_KEY, JSON.stringify(this.prefs));
  }

  private loadState(): void {
    const w = localStorage.getItem(LS_WIDGETS_KEY);
    if (w) {
      const keys = JSON.parse(w) as WidgetKey[];
      const restored = keys
        .map(k => this.allWidgets.find(x => x.key === k))
        .filter(Boolean) as Widget[];
      if (restored.length) this.widgets = restored;
    }

    const p = localStorage.getItem(LS_PREFS_KEY);
    if (p) {
      this.prefs = { ...this.prefs, ...(JSON.parse(p) as Partial<DashboardPrefs>) };
    }
  }
}
