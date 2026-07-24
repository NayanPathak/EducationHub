import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { CourseService } from '../../services/course.service';
import { Course } from '../../models/course.model';

@Component({
  selector: 'app-educatorviewcourse',
  templateUrl: './educatorviewcourse.component.html',
  styleUrls: ['./educatorviewcourse.component.css']
})
export class EducatorviewcourseComponent implements OnInit {
  courses: Course[] = [];
  isLoading = true;

  constructor(
    private courseService: CourseService,
    public router: Router
  ) {}

  ngOnInit(): void {
    this.loadCourses();
  }

  loadCourses(): void {
    this.isLoading = true;
    this.courseService.getAllCourses().subscribe({
      next: (data) => {
        this.courses = data;
        this.isLoading = false;
      },
      error: () => {
        this.isLoading = false;
      }
    });
  }

  addCourse(): void {
    this.router.navigate(['/educator/addcourse']);
  }

  editCourse(courseId: number | undefined): void {
    if (courseId) {
      this.router.navigate(['/educator/editcourse', courseId]);
    }
  }

  manageMaterials(courseId: number | undefined): void {
    if (courseId) {
      this.router.navigate(['/educator/materials'], {
        queryParams: { courseId }
      });
    }
  }

  deleteCourse(courseId: number | undefined): void {
    if (!courseId) return;
    if (!confirm('Are you sure you want to delete this course?')) return;

    this.courseService.deleteCourse(courseId).subscribe({
      next: () => {
        this.loadCourses();
      },
      error: (err) => {
        alert(err.error || 'Failed to delete course');
      }
    });
  }
}

