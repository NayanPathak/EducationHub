using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using dotnetapp.Data;
using dotnetapp.Exceptions;
using dotnetapp.Models;


namespace dotnetapp.Services
{
    public class EnrollmentService
    {
        private readonly ApplicationDbContext db;

        public EnrollmentService(ApplicationDbContext db1)
        {
            db = db1;
        }

        // Get All Enrollments in list
        public async Task<IEnumerable<Enrollment>> GetAllEnrollments()
        {
            return await db.Enrollments.Include(e => e.User).Include(e => e.Course).ToListAsync();
        }

        // Get Enrollment By Id
        public async Task<Enrollment> GetEnrollmentById(int enrollmentId)
        {
            return await db.Enrollments.Include(e => e.User).Include(e => e.Course).FirstOrDefaultAsync(e => e.EnrollmentId == enrollmentId);
        }

        // Add Enrollment
        public async Task<bool> AddEnrollment(Enrollment enrollment)
        {
            bool alreadyExists = await db.Enrollments.AnyAsync(e =>
                e.UserId == enrollment.UserId &&
                e.CourseId == enrollment.CourseId);

            if (alreadyExists)
            {
                throw new EnrollmentException(
                    "Enrollment request already exists");
            }

            enrollment.EnrollmentDate = DateTime.Now;
            enrollment.Status = "Pending";

            await db.Enrollments.AddAsync(enrollment);

            await db.SaveChangesAsync();

            return true;
        }

        // Update Enrollment by id.
        public async Task<bool> UpdateEnrollment(int enrollmentId, Enrollment enrollment)
        {
            var existingEnrollment = await db.Enrollments
                .FirstOrDefaultAsync(e => e.EnrollmentId == enrollmentId);

            if (existingEnrollment == null)
            {
                return false;
            }
            existingEnrollment.Status = enrollment.Status;

            await db.SaveChangesAsync();

            return true;
        }

        // Delete Enrollment by id.
        public async Task<bool> DeleteEnrollment(int enrollmentId)
        {
            var enrollment = await db.Enrollments
                .FirstOrDefaultAsync(e => e.EnrollmentId == enrollmentId);

            if (enrollment == null)
            {
                return false;
            }

            db.Enrollments.Remove(enrollment);
            await db.SaveChangesAsync();

            return true;
        }

        // Get Enrollments By UserId
        public async Task<IEnumerable<Enrollment>> GetEnrollmentsByUserId(int userId)
        {
            return await db.Enrollments.Include(e => e.User).Include(e => e.Course).Where(e => e.UserId == userId).ToListAsync();
        }

        //Get Entrollment by course Id
        public async Task<IEnumerable<Enrollment>> GetEnrollmentsByCourseId(int courseId)
        {
            return await db.Enrollments
                .Include(e => e.User)
                .Include(e => e.Course)
                .Where(e => e.CourseId == courseId)
                .ToListAsync();
        }

        //Get pending requests
        public async Task<IEnumerable<Enrollment>> GetPendingEnrollments()
        {
            return await db.Enrollments
                .Include(e => e.User)
                .Include(e => e.Course)
                .Where(e => e.Status == "Pending")
                .ToListAsync();
        }

        //Accept Request
        public async Task<bool> ApproveEnrollment(int enrollmentId)
        {
            var enrollment = await db.Enrollments
                .FirstOrDefaultAsync(e =>
                    e.EnrollmentId == enrollmentId);

            if (enrollment == null)
                return false;

            enrollment.Status = "Enrolled";

            await db.SaveChangesAsync();

            return true;
        }

        //Reject Request
        public async Task<bool>RejectEnrollment(int enrollmentId)
        {
            var enrollment = await db.Enrollments
                .FirstOrDefaultAsync(e =>
                    e.EnrollmentId == enrollmentId);

            if (enrollment == null)
                return false;

            enrollment.Status = "Rejected";

            await db.SaveChangesAsync();

            return true;
        }
    }
}


