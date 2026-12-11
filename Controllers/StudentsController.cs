using Microsoft.AspNetCore.Mvc;
using StudentApiLogging.Models;

namespace StudentApiLogging.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly ILogger<StudentsController> _logger;

        private static readonly List<Student> _students = new()
        {
            new Student { Id = 1, Name = "Arun", Department = "CSE" },
            new Student { Id = 2, Name = "Priya", Department = "ECE" },
            new Student { Id = 3, Name = "Karthik", Department = "IT" }
        };

        public StudentsController(ILogger<StudentsController> logger)
        {
            _logger = logger;
        }

        // GET: api/students
        [HttpGet]
        public ActionResult<IEnumerable<Student>> GetAllStudents()
        {
            _logger.LogInformation("Retrieved all students. TotalCount: {StudentCount}", _students.Count);
            return Ok(_students);
        }

        // GET: api/students/{id}
        [HttpGet("{id:int}")]
        public ActionResult<Student> GetStudentById(int id)
        {
            var student = _students.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                _logger.LogWarning("Student lookup failed. Student with ID {StudentId} was not found.", id);
                return NotFound(new { Message = $"Student with ID {id} not found." });
            }

            _logger.LogInformation("Successfully retrieved student with ID {StudentId} and Name {StudentName}.", student.Id, student.Name);
            return Ok(student);
        }

        // POST: api/students
        [HttpPost]
        public ActionResult<Student> AddStudent([FromBody] Student newStudent)
        {
            if (newStudent == null || string.IsNullOrWhiteSpace(newStudent.Name))
            {
                _logger.LogWarning("Invalid student creation attempt with empty payload or missing Name.");
                return BadRequest(new { Message = "Student Name is required." });
            }

            newStudent.Id = _students.Count > 0 ? _students.Max(s => s.Id) + 1 : 1;
            _students.Add(newStudent);

            _logger.LogInformation("Added new student with ID {StudentId} in Department {Department}.", newStudent.Id, newStudent.Department);
            return CreatedAtAction(nameof(GetStudentById), new { id = newStudent.Id }, newStudent);
        }

        // DELETE: api/students/{id}
        [HttpDelete("{id:int}")]
        public IActionResult DeleteStudent(int id)
        {
            var student = _students.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                _logger.LogWarning("Delete failed. Student with ID {StudentId} does not exist.", id);
                return NotFound(new { Message = $"Student with ID {id} not found." });
            }

            _students.Remove(student);
            _logger.LogInformation("Deleted student with ID {StudentId}.", id);
            return Ok(new { Message = $"Student with ID {id} deleted successfully." });
        }

        // GET: api/students/simulate-error (Test endpoint for LogError requirement)
        [HttpGet("simulate-error")]
        public IActionResult SimulateUnexpectedError()
        {
            try
            {
                throw new InvalidOperationException("Simulated database connection failure while fetching student records.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while processing student request.");
                return StatusCode(500, new { Message = "An unexpected internal server error occurred." });
            }
        }
    }
}
