import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { CourseService } from '../../services/course.service';
import { Course } from '../../models/course.model';

@Component({
  selector: 'app-navbar',
  templateUrl: './navbar.component.html',
  styleUrls: ['./navbar.component.css']
})
export class NavbarComponent implements OnInit {
  isLoggedIn = false;
  userRole: string | null = null;
  username: string | null = null;
  isMobileMenuOpen = false;
  showSearchDropdown = false;
  searchTerm = '';
  courses: Course[] = [];

  constructor(
    public authService: AuthService,
    public router: Router,
    private courseService: CourseService
  ) {}

  ngOnInit(): void {
    this.isLoggedIn = this.authService.isLoggedIn();
    this.userRole = this.authService.getUserRole();
    this.username = this.authService.getUsername();
  }

  ngDoCheck(): void {
    this.isLoggedIn = this.authService.isLoggedIn();
    this.userRole = this.authService.getUserRole();
    this.username = this.authService.getUsername();
  }

  toggleMobileMenu(): void {
    this.isMobileMenuOpen = !this.isMobileMenuOpen;
  }

  onSearch(): void {
    if (this.searchTerm.trim()) {
      this.router.navigate(['/courses'], {
        queryParams: { search: this.searchTerm.trim() }
      });
      this.showSearchDropdown = false;
      this.searchTerm = '';
    }
  }

  onSearchInput(): void {
    if (this.searchTerm.length >= 2) {
      this.courseService.getAllCourses().subscribe({
        next: (data) => {
          const term = this.searchTerm.toLowerCase();
          this.courses = data.filter(
            (c) =>
              c.title.toLowerCase().includes(term) ||
              c.category.toLowerCase().includes(term) ||
              c.level.toLowerCase().includes(term)
          );
          this.showSearchDropdown = this.courses.length > 0;
        }
      });
    } else {
      this.showSearchDropdown = false;
      this.courses = [];
    }
  }

  goToCourse(courseId: number | undefined): void {
    if (courseId) {
      this.router.navigate(['/courses'], {
        queryParams: { courseId }
      });
    }
    this.showSearchDropdown = false;
    this.searchTerm = '';
  }

  login(): void {
    this.router.navigate(['/login']);
  }

  logout(): void {
    this.authService.logout();
    this.isLoggedIn = false;
    this.userRole = null;
    this.router.navigate(['/home']);
  }
}

