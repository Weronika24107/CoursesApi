using CoursesApi.Data;
using CoursesApi.Dtos;
using CoursesApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoursesApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly AppDbContext _db;
    public CoursesController(AppDbContext db) => _db = db;

    // POST /api/courses/with-enrollments
    [HttpPost("with-enrollments")]
    public async Task<IActionResult> CreateCourseWithEnrollments([FromBody] CourseWithEnrollmentsCreateDto dto)
    {
        if (dto.Students is null || dto.Students.Count == 0)
            return BadRequest(new { message = "Students list is required." });

        var course = new Course
        {
            Title = dto.Title,
            Credits = dto.Credits,
            Teacher = dto.Teacher
        };

        _db.Courses.Add(course);
        await _db.SaveChangesAsync(); // żeby kurs dostał Id

        var enrollmentsResponse = new List<object>();

        foreach (var s in dto.Students)
        {
            // student “po imię+nazwisko+email”
            var existingStudent = await _db.Students
                .FirstOrDefaultAsync(x =>
                    x.FirstName == s.FirstName &&
                    x.LastName == s.LastName &&
                    x.Email == s.Email);

            if (existingStudent is null)
            {
                existingStudent = new Student
                {
                    FirstName = s.FirstName,
                    LastName = s.LastName,
                    Email = s.Email
                };
                _db.Students.Add(existingStudent);
                await _db.SaveChangesAsync();
            }

            // enrollment (unikalne po (StudentId, CourseId))
            var enrollment = new Enrollment
            {
                StudentId = existingStudent.Id,
                CourseId = course.Id,
                EnrollmentDate = DateTime.Now
            };

            _db.Enrollments.Add(enrollment);

            enrollmentsResponse.Add(new
            {
                studentId = existingStudent.Id,
                firstName = existingStudent.FirstName,
                lastName = existingStudent.LastName,
                email = existingStudent.Email,
                enrollmentDate = enrollment.EnrollmentDate
            });
        }

        await _db.SaveChangesAsync();

        return Ok(new
        {
            message = "Kurs został utworzony i studenci zostali zapisani.",
            course = new
            {
                id = course.Id,
                title = course.Title,
                credits = course.Credits,
                teacher = course.Teacher
            },
            enrollments = enrollmentsResponse
        });
    }

    // PUT /api/courses/{id}
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateCourse(int id, [FromBody] CourseUpdateDto dto)
    {
        var course = await _db.Courses.FirstOrDefaultAsync(c => c.Id == id);
        if (course is null) return NotFound(new { message = "Course not found." });

        course.Title = dto.Title;
        course.Credits = dto.Credits;
        course.Teacher = dto.Teacher;

        await _db.SaveChangesAsync();

        return Ok(new
        {
            message = "Course updated.",
            course = new { id = course.Id, title = course.Title, credits = course.Credits, teacher = course.Teacher }
        });
    }

    // DELETE /api/courses/{id}
    // (bez cascade — najpierw kasujemy Enrollment, potem Course)
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteCourse(int id)
    {
        var course = await _db.Courses
            .Include(c => c.Enrollments)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (course is null) return NotFound(new { message = "Course not found." });

        _db.Enrollments.RemoveRange(course.Enrollments);
        _db.Courses.Remove(course);

        await _db.SaveChangesAsync();

        return Ok(new { message = "Course deleted (with enrollments)." });
    }
}
