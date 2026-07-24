using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using dotnetapp.Exceptions;
using dotnetapp.Models;
using dotnetapp.Data;
using dotnetapp.Services;

namespace dotnetapp.Controllers
{
    [ApiController]
    [Route("api/course")]
    public class CourseController : ControllerBase
    {
        private readonly CourseService cs;

        public CourseController(CourseService courseService)
        {
            cs = courseService;
        }

        // Get All Courses
        [Authorize(Roles = "Educator,Student")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Course>>> GetAllCourses()
        {
            var courses = await cs.GetAllCourses();
            return Ok(courses);
        }

        // Get Course By Id
        [Authorize(Roles = "Educator,Student")]
        [HttpGet("{courseId}")]
        public async Task<ActionResult<Course>> GetCourseById(int courseId)
        {
            var courses = await cs.GetCourseByld(courseId);

            if (courses == null || !courses.Any())
            {
                return NotFound("Cannot find any course");
            }

            return Ok(courses);
        }

        // Add Course
        [Authorize(Roles = "Educator")]
        [HttpPost]
        public async Task<ActionResult> AddCourse([FromBody] Course course)
        {
            try
            {
                var result = await cs.AddCourse(course);

                if (result)
                {
                    return Ok("Course added successfully");
                }

                return StatusCode(500, "Failed to add course");
            }
            catch (CourseException ex)
            {
                return StatusCode(500, ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // Update Course
        [Authorize(Roles = "Educator")]
        [HttpPut("{courseId}")]
        public async Task<ActionResult> UpdateCourse(int courseId, [FromBody] Course course)
        {
            try
            {
                var result = await cs.UpdateCourse(courseId, course);

                if (!result)
                {
                    return NotFound("Cannot find any course");
                }

                return Ok("Course updated successfully");
            }
            catch (CourseException ex)
            {
                return StatusCode(500, ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // Delete Course
        [Authorize(Roles = "Educator")]
        [HttpDelete("{courseId}")]
        public async Task<ActionResult> DeleteCourse(int courseId)
        {
            try
            {
                var result = await cs.DeleteCourse(courseId);

                if (!result)
                {
                    return NotFound("Cannot find any course");
                }

                return Ok("Course deleted successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}