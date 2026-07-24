import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { CourseService } from '../../services/course.service';
import { Course } from '../../models/course.model';

@Component({
  selector: 'app-educatoraddcourse',
  templateUrl: './educatoraddcourse.component.html',
  styleUrls: ['./educatoraddcourse.component.css']
})
export class EducatoraddcourseComponent {
  course: Course = {
    title: '',
    description: '',
    courseStartDate: '',
    courseEndDate: '',
    category: '',
    level: 'Beginner'
  };
  isLoading = false;
  errorMessage = '';

  constructor(
    private courseService: CourseService,
    public router: Router
  ) {}

  addCourse(): void {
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

    this.courseService.addCourse(this.course).subscribe({
      next: () => {
        this.router.navigate(['/educator/courses']);
      },
      error: (err) => {
        this.isLoading = false;
        this.errorMessage = err.error || 'Failed to add course.';
      }
    });
  }
}

