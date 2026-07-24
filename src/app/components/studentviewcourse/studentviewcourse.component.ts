import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { CourseService } from '../../services/course.service';
import { EnrollmentService } from '../../services/enrollment.service';
import { AuthService } from '../../services/auth.service';
import { Course } from '../../models/course.model';

@Component({
  selector: 'app-studentviewcourse',
  templateUrl: './studentviewcourse.component.html',
  styleUrls: ['./studentviewcourse.component.css']
})
export class StudentviewcourseComponent implements OnInit {
  courses: Course[] = [];
  filteredCourses: Course[] = [];
  categories: string[] = [];
  isLoading = true;
  selectedCourse: Course | null = null;
  searchTerm = '';
  filterCategory = '';
  filterLevel = '';
  sortBy = '';
  enrolledCourseIds: Set<number> = new Set();

  constructor(
    private courseService: CourseService,
    private enrollmentService: EnrollmentService,
    private authService: AuthService,
    private route: ActivatedRoute,
    public router: Router
  ) {}

  get isLoggedIn(): boolean {
    return this.authService.isLoggedIn();
  }

  get isStudent(): boolean {
    return this.authService.getUserRole() === 'Student';
  }

  ngOnInit(): void {
    this.loadCourses();
    this.route.queryParams.subscribe(params => {
      if (params['search']) {
        this.searchTerm = params['search'];
      }
      if (params['courseId']) {
        const id = Number(params['courseId']);
        this.courseService.getCourseById(id).subscribe({
          next: (data) => {
            if (data.length > 0) {
              this.selectedCourse = data[0];
            }
          }
        });
      }
    });
  }

  loadCourses(): void {
    this.isLoading = true;
    this.courseService.getAllCourses().subscribe({
      next: (data) => {
        this.courses = data;
        this.categories = [...new Set(data.map(c => c.category))].filter(Boolean);
        this.filterCourses();
        this.isLoading = false;
        if (this.isStudent) {
          this.loadEnrolledCourses();
        }
      },
      error: () => {
        this.isLoading = false;
      }
    });
  }

  loadEnrolledCourses(): void {
    const userId = this.authService.getUserId();
    if (!userId) return;
    this.enrollmentService.getEnrollmentsByUserId(userId).subscribe({
      next: (enrollments) => {
        this.enrolledCourseIds = new Set(
          enrollments.filter(e => e.status === 'Enrolled').map(e => e.courseId)
        );
      }
    });
  }

  isEnrolled(courseId: number): boolean {
    return this.enrolledCourseIds.has(courseId);
  }

  filterCourses(): void {
    let result = [...this.courses];

    if (this.searchTerm) {
      const term = this.searchTerm.toLowerCase();
      result = result.filter(c =>
        c.title.toLowerCase().includes(term) ||
        c.description.toLowerCase().includes(term) ||
        c.category.toLowerCase().includes(term)
      );
    }

    if (this.filterCategory) {
      result = result.filter(c => c.category === this.filterCategory);
    }

    if (this.filterLevel) {
      result = result.filter(c => c.level === this.filterLevel);
    }

    // Sort
    switch (this.sortBy) {
      case 'title':
        result.sort((a, b) => a.title.localeCompare(b.title));
        break;
      case 'title_desc':
        result.sort((a, b) => b.title.localeCompare(a.title));
        break;
      case 'date':
        result.sort((a, b) => a.courseStartDate.localeCompare(b.courseStartDate));
        break;
      case 'date_desc':
        result.sort((a, b) => b.courseStartDate.localeCompare(a.courseStartDate));
        break;
    }

    this.filteredCourses = result;
  }

  openCourseDetail(course: Course): void {
    this.selectedCourse = course;
  }

  enrollCourse(course: Course): void {
    if (!this.isLoggedIn) {
      this.router.navigate(['/login'], {
        queryParams: { returnUrl: `/courses?courseId=${course.courseId}` }
      });
      return;
    }

    if (course.courseId) {
      this.enrollmentService.addEnrollment({ courseId: course.courseId }).subscribe({
        next: () => {
          this.loadEnrolledCourses();
          this.selectedCourse = null;
        },
        error: (err) => {
          const msg = err.error?.message || err.error || 'Enrollment failed';
          alert(typeof msg === 'string' ? msg : 'Enrollment request already exists');
        }
      });
    }
  }
}

