import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { CourseService } from '../../services/course.service';
import { Course } from '../../models/course.model';

@Component({
  selector: 'app-educatoreditcourse',
  templateUrl: './educatoreditcourse.component.html',
  styleUrls: ['./educatoreditcourse.component.css']
})
export class EducatoreditcourseComponent implements OnInit {
  course: Course = {
    title: '',
    description: '',
    courseStartDate: '',
    courseEndDate: '',
    category: '',
    level: 'Beginner'
  };
  courseId: number | null = null;
  isLoading = false;
  isLoadingCourse = true;
  errorMessage = '';

  constructor(
    private courseService: CourseService,
    private route: ActivatedRoute,
    public router: Router
  ) {}

  ngOnInit(): void {
    this.route.params.subscribe(params => {
      this.courseId = Number(params['courseId']);
      if (this.courseId) {
        this.loadCourse();
      }
    });
  }

  loadCourse(): void {
    if (!this.courseId) return;
    this.isLoadingCourse = true;
    this.courseService.getCourseById(this.courseId).subscribe({
      next: (data) => {
        if (data.length > 0) {
          const c = data[0];
          this.course = {
            title: c.title,
            description: c.description,
            courseStartDate: c.courseStartDate,
            courseEndDate: c.courseEndDate,
            category: c.category,
            level: c.level
          };
        }
        this.isLoadingCourse = false;
      },
      error: () => {
        this.isLoadingCourse = false;
        this.errorMessage = 'Failed to load course.';
      }
    });
  }

  updateCourse(): void {
    if (!this.courseId) return;
    if (!this.course.title || !this.course.description || !this.course.category || 
        !this.course.courseStartDate || !this.course.courseEndDate) {
      this.errorMessage = 'All fields are required.';
      return;
    }
    if (this.course.courseEndDate < this.course.courseStartDate) {
      this.errorMessage = 'End date must be after start date.';
      return;
    }

    this.isLoading = true;
    this.errorMessage = '';

    this.courseService.updateCourse(this.courseId, this.course).subscribe({
      next: () => {
        this.router.navigate(['/educator/courses']);
      },
      error: (err) => {
        this.isLoading = false;
        this.errorMessage = err.error || 'Failed to update course.';
      }
    });
  }
}
