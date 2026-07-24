import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-registration',
  templateUrl: './registration.component.html',
  styleUrls: ['./registration.component.css']
})
export class RegistrationComponent {
  user = {
    username: '',
    email: '',
    password: '',
    confirmPassword: '',
    mobileNumber: '',
    userRole: 'Student'
  };
  isLoading = false;
  errorMessage = '';
  successMessage = '';
  showOtpVerification = false;
  otpCode = '';

  constructor(
    private authService: AuthService,
    public router: Router
  ) {}

  register(): void {
    if (!this.user.username || !this.user.email || !this.user.password || !this.user.mobileNumber) {
      this.errorMessage = 'All fields are required.';
      return;
    }
    if (this.user.password.length < 6) {
      this.errorMessage = 'Password must be at least 6 characters.';
      return;
    }
    if (this.user.password !== this.user.confirmPassword) {
      this.errorMessage = 'Passwords do not match.';
      return;
    }
    if (!/^[0-9]{10}$/.test(this.user.mobileNumber)) {
      this.errorMessage = 'Mobile number must be 10 digits.';
      return;
    }

    this.isLoading = true;
    this.errorMessage = '';

    this.authService.register({
      username: this.user.username,
      email: this.user.email,
      password: this.user.password,
      mobileNumber: this.user.mobileNumber,
      userRole: this.user.userRole
    }).subscribe({
      next: (res) => {
        this.isLoading = false;
        this.successMessage = res.message || 'Registration successful!';
        // Send OTP for email verification
        this.authService.sendOtp({ email: this.user.email }).subscribe({
          next: () => {
            this.showOtpVerification = true;
          }
        });
      },
      error: (err) => {
        this.isLoading = false;
        this.errorMessage = err.error?.message || 'Registration failed. Please try again.';
      }
    });
  }

  verifyEmail(): void {
    if (!this.otpCode) {
      this.errorMessage = 'Please enter the OTP code.';
      return;
    }

    this.isLoading = true;
    this.authService.verifyOtp({ email: this.user.email, code: this.otpCode }).subscribe({
      next: () => {
        this.isLoading = false;
        this.router.navigate(['/login']);
      },
      error: (err) => {
        this.isLoading = false;
        this.errorMessage = err.error?.message || 'Invalid OTP.';
      }
    });
  }
}

