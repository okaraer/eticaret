import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';
import { AlertService } from '../../core/services/alert.service';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './register.component.html'
})
export class RegisterComponent {
  private readonly fb = inject(FormBuilder);
  private readonly authService = inject(AuthService);
  private readonly alertService = inject(AlertService);
  private readonly router = inject(Router);

  submitted = false;
  isSubmitting = false;
  form = this.fb.group({
    firstName: ['', Validators.required],
    lastName: ['', Validators.required],
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(8)]]
  });

  hasError(controlName: 'firstName' | 'lastName' | 'email' | 'password'): boolean {
    const control = this.form.get(controlName);
    return !!control && control.invalid && (control.touched || this.submitted);
  }

  submit(): void {
    this.submitted = true;

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.isSubmitting = true;
    const { firstName, lastName, email, password } = this.form.getRawValue();
    this.authService.register(email!, password!, firstName!, lastName!).subscribe({
      next: () => {
        this.alertService.success('Kayıt Başarılı', 'Hesabınız oluşturuldu.').then(() => {
          this.router.navigate(['/products']);
        });
      },
      error: (err: HttpErrorResponse) => {
        this.alertService.showHttpError('Kayıt Başarısız', err, 'Kayıt başarısız');
        this.isSubmitting = false;
      },
      complete: () => (this.isSubmitting = false)
    });
  }
}

