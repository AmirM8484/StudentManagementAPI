
using Microsoft.AspNetCore.Mvc;
using StudentManagementAPI.Models;

namespace StudentManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : BaseApiController
    {
        private static List<Student> students = new List<Student>
        {
            new Student { Id = 1, Name = "Ali", Major = "Computer", Grade = 18 },
            new Student { Id = 2, Name = "Sara", Major = "IT", Grade = 19 },
            new Student { Id = 3, Name = "Reza", Major = "Software", Grade = 16 }
        };

        // Get all students
        [HttpGet]
        public IActionResult GetAll()
        {
            return SuccessResponse(students);
        }

        // Get student by ID
        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);

            if (student == null)
                return ErrorResponse(404, "Student not found");

            return SuccessResponse(student);
        }

        // Add new student
        [HttpPost]
        public IActionResult Add(Student student)
        {
            student.Id = students.Count == 0
                ? 1 : students.Max(s => s.Id) + 1;

            students.Add(student);

            return CreatedAtAction(
                nameof(GetById),
                new { id = student.Id },
                student);
        }

        // Update student
        [HttpPut("{id:int}")]
        public IActionResult Update(int id, Student updatedStudent)
        {
            var student = students.FirstOrDefault(s => s.Id == id);

            if (student == null)
                return ErrorResponse(404, "Student not found");

            student.Name = updatedStudent.Name;
            student.Major = updatedStudent.Major;
            student.Grade = updatedStudent.Grade;

            return SuccessResponse(student);
        }

        // Delete student
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);

            if (student == null)
                return ErrorResponse(404, "Student not found");

            students.Remove(student);

            return SuccessResponse("Student deleted successfully");
        }

        // Search student by name
        [HttpGet("search/{name}")]
        public IActionResult Search(string name)
        {
            var result = students
                .Where(s => s.Name.Contains(
                    name, StringComparison.OrdinalIgnoreCase))
                .ToList();

            return SuccessResponse(result);
        }

        // Calculate average grade
        [HttpGet("average")]
        public IActionResult Average()
        {
            if (students.Count == 0)
                return ErrorResponse(400, "No students available");

            double average = students.Average(s => s.Grade);

            return SuccessResponse(new { Average = average });
        }

        // Demonstrate 403 response
        [HttpGet("restricted")]
        public IActionResult Restricted()
        {
            return ErrorResponse(403, "Access is forbidden");
        }

        // Get students by major
        [HttpGet("major/{major}")]
        public IActionResult GetByMajor(string major)
        {
            var result = students
                .Where(s => s.Major.Equals(
                    major, StringComparison.OrdinalIgnoreCase))
                .ToList();

            return SuccessResponse(result);
        }

        // Get students statistics
        [HttpGet("statistics")]
        public IActionResult GetStatistics()
        {
            if (students.Count == 0)
                return ErrorResponse(400, "No students available");

            var statistics = new
            {
                TotalStudents = students.Count,
                AverageGrade = students.Average(s => s.Grade),
                HighestGrade = students.Max(s => s.Grade),
                LowestGrade = students.Min(s => s.Grade)
            };

            return SuccessResponse(statistics);
        }

    }


}


