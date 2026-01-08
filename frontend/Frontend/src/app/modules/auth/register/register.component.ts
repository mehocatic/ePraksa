import { Component, inject } from '@angular/core';
import { FormBuilder, Validators, FormGroup } from '@angular/forms';
import { Router } from '@angular/router';
import { BaseComponent } from '../../../core/components/base-classes/base-component';
import { UsersApi, CreateUserCommand } from '../../../api-services/users/users-api';
import { StudentProfilesApi, CreateStudentProfileCommand } from '../../../api-services/student-profiles/student-profiles-api';
import { CompanyProfilesApi, CreateCompanyProfileCommand } from '../../../api-services/company-profiles/company-profiles-api';
import { AuthFacadeService } from '../../../core/services/auth/auth-facade.service';
import { LoginCommand } from '../../../api-services/auth/auth-api.model';
import { catchError, switchMap, tap } from 'rxjs/operators';
import { of, throwError } from 'rxjs';


type UserRole = 'student' | 'company' | null;


@Component({
  selector: 'app-register',
  standalone: false,
  templateUrl: './register.component.html',
  styleUrl: './register.component.scss',
})
export class RegisterComponent extends BaseComponent {
  private fb = inject(FormBuilder);
  private router = inject(Router);
  private usersApi = inject(UsersApi);
  private studentApi = inject(StudentProfilesApi);
  private companyApi = inject(CompanyProfilesApi);
  private auth = inject(AuthFacadeService);


  step = 1;
  selectedRole: UserRole = null;
  hidePassword = true;
  passwordStrengthLabel: 'Weak' | 'Medium' | 'Strong' | null = null;
  passwordStrengthClass: 'weak' | 'medium' | 'strong' | null = null;

  onPasswordInput() {
    const value = this.form.get('password')?.value || '';

    let score = 0;
    if (value.length >= 8) score++;
    if (/[A-Z]/.test(value)) score++;
    if (/[a-z]/.test(value)) score++;
    if (/\d/.test(value)) score++;
    if (/[@$!%*?&]/.test(value)) score++;

    if (!value) {
      this.passwordStrengthLabel = null;
      this.passwordStrengthClass = null;
    } else if (score <= 2) {
      this.passwordStrengthLabel = 'Weak';
      this.passwordStrengthClass = 'weak';
    } else if (score === 3 || score === 4) {
      this.passwordStrengthLabel = 'Medium';
      this.passwordStrengthClass = 'medium';
    } else {
      this.passwordStrengthLabel = 'Strong';
      this.passwordStrengthClass = 'strong';
    }
  }

  form: FormGroup = this.fb.group({});





  selectRole(role: UserRole) {
    this.selectedRole = role;
    this.step = 2;
    this.buildForm();
  }


  goBack() {
    if (this.step === 2) {
      this.step = 1;
      this.selectedRole = null;
      this.errorMessage = null;
    } else {
      this.router.navigate(['/auth/login']);
    }
  }


  private buildForm() {
    if (this.selectedRole === 'student') {
      this.form = this.fb.group({
        email: ['', [Validators.required, Validators.email]],
        password: ['', [Validators.required, Validators.minLength(6)]],
        firstName: ['', Validators.required],
        lastName: ['', Validators.required],
        faculty: [''],
        // birthDate and cityId skipped for simplicity in first iteration, can be added later
      });
    } else {
      this.form = this.fb.group({
        email: ['', [Validators.required, Validators.email]],
        password: ['', [Validators.required, Validators.minLength(6)]],
        companyName: ['', Validators.required],
        website: [''],
        description: ['']
      });
    }
  }


  onSubmit() {
    if (this.form.invalid || this.isLoading) return;


    this.startLoading();


    const formVal = this.form.value;
    const userType = this.selectedRole === 'student' ? 'Student' : 'Company';


    const createUserCmd: CreateUserCommand = {
      email: formVal.email,
      password: formVal.password,
      userType: userType
    };


    // 1. Create User
    this.usersApi.create(createUserCmd).pipe(
      // 2. Login to get token
      switchMap((createdUser) => {
        const loginCmd: LoginCommand = {
          email: formVal.email,
          password: formVal.password,
          fingerprint: null
        };
        return this.auth.login(loginCmd).pipe(
          catchError(err => {
            console.error('Auto-login failed', err);
            return throwError(() => new Error('Registration successful, but auto-login failed. Please log in manually.'));
          })
        );
      }),
      // 3. Create Profile
      switchMap((_) => {
        const currentUser = this.auth.currentUser();
        if (!currentUser) throw new Error('User context missing after login');



        if (this.selectedRole === 'student') {
          const profileCmd: CreateStudentProfileCommand = {
            userId: currentUser.userId,
            firstName: formVal.firstName,
            lastName: formVal.lastName,
            faculty: formVal.faculty
          };
          return this.studentApi.create(profileCmd);
        } else {
          const profileCmd: CreateCompanyProfileCommand = {
            userId: currentUser.userId,
            name: formVal.companyName,
            website: formVal.website,
            description: formVal.description
          };
          return this.companyApi.create(profileCmd);
        }
      })
    ).subscribe({
      next: () => {
        this.stopLoading();
        // Use CurrentUserService to get the correct route, or hardcode the correct new path
        const target = this.selectedRole === 'student' ? '/student/dashboard' : '/dashboard/company';
        this.router.navigate([target]);
      },
      error: (err) => {
        this.stopLoading(err.message || 'Registration failed. Please try again.');
        console.error('Registration error', err);
      }
    });
  }
}