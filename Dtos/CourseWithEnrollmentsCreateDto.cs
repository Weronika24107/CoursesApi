namespace CoursesApi.Dtos;

public record CourseWithEnrollmentsCreateDto(
    string Title,
    string Credits,
    string Teacher,
    List<StudentCreateDto> Students
);
