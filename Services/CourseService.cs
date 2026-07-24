
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using dotnetapp.Data;
using dotnetapp.Exceptions;
using dotnetapp.Data;
using dotnetapp.Models;
 
namespace dotnetapp.Services
{
    public class CourseService
    {
        private readonly ApplicationDbContext _context;
 
        public CourseService(ApplicationDbContext context)
        {
            _context = context;
        }
 
        // 1. Get all courses
        public async Task<IEnumerable<Course>> GetAllCourses()
        {
            return await _context.Courses.ToListAsync();
        }
 
        // 2. Get course by Id
        public async Task<Course> GetCourseById(int courseId)
        {
            return await _context.Courses
                .FirstOrDefaultAsync(c => c.CourseId == courseId);
        }
 
        // 3. Add course
        public async Task<bool> AddCourse(Course course)
        {
            var existingCourse = await _context.Courses
                .FirstOrDefaultAsync(c => c.Title == course.Title);
 
            if (existingCourse != null)
            {
                throw new CourseException("A course with the same name already exists");
            }
 
            await _context.Courses.AddAsync(course);
            await _context.SaveChangesAsync();
 
            return true;
        }
 
        // 4. Update course
        public async Task<bool> UpdateCourse(int courseId, Course course)
        {
            var existingCourse = await _context.Courses
                .FirstOrDefaultAsync(c => c.CourseId == courseId);
 
            if (existingCourse == null)
            {
                return false;
            }
 
            // Overlapping dates validation (commented as per requirement)
            /*
            var overlappingCourse = await _context.Courses
                .AnyAsync(c =>
                    c.CourseId != courseId &&
                    c.CourseStartDate <= course.CourseEndDate &&
                    c.CourseEndDate >= course.CourseStartDate);
 
            if (overlappingCourse)
            {
                throw new CourseException("There is already a course scheduled for these dates");
            }
            */
 
            existingCourse.Title = course.Title;
            existingCourse.Description = course.Description;
            existingCourse.CourseStartDate = course.CourseStartDate;
            existingCourse.CourseEndDate = course.CourseEndDate;
            existingCourse.Category = course.Category;
            existingCourse.Level = course.Level;
 
            await _context.SaveChangesAsync();
 
            return true;
        }
 
        // 5. Delete course
        public async Task<bool> DeleteCourse(int courseId)
        {
            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.CourseId == courseId);
 
            if (course == null)
            {
                return false;
            }
 
            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();
 
            return true;
        }
 
        // 6. Get courses by Id
        public async Task<IEnumerable<Course>> GetCourseByld(int courseId)
        {
            return await _context.Courses
                .Where(c => c.CourseId == courseId)
                .ToListAsync();
        }
    }
}
