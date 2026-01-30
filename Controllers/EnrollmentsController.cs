using CoursesApi.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoursesApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EnrollmentsController : ControllerBase
{
    private readonly AppDbContext _db;
    public EnrollmentsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _db.Enrollments
            .Include(e => e.Student)
            .Include(e => e.Course)
            .Select(e => new
            {
                student = new
                {
                    id = e.Student.Id,
                    firstName = e.Student.FirstName,
                    lastName = e.Student.LastName,
                    email = e.Student.Email
                },
                course = new
                {
                    id = e.Course.Id,
                    title = e.Course.Title,
                    teacher = e.Course.Teacher
                },
                enrollmentDate = e.EnrollmentDate
            })
            .ToListAsync();

        return Ok(result);
    }
}
