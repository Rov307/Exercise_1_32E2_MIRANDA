using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace Exercise_1_32E2_MIRANDA.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly ILogger<StudentController> _logger;
        private static int _nextId = 1; // Simulate an auto-incrementing ID

        public StudentController(ILogger<StudentController> logger)
        {
            _logger = logger;
        }

        // GET: Simple greeting
        [HttpGet("hello")]
        public IActionResult GetHello([FromQuery] string? name, [FromQuery] string? age)
        {
            var response = new { message = $"Hello {name} - Age: {age}" };
            return Ok(JsonSerializer.Serialize(response));
        }

        // GET: Greeting with name parameter in URL
        [HttpGet("hello/{name}")]
        public IActionResult GetHelloByName(string name)
        {
            var response = new { message = $"Hello {name}" };
            return Ok(JsonSerializer.Serialize(response));
        }

        // POST: Create new student
        [HttpPost("hello")]
        public IActionResult PostHello([FromBody] dynamic dto)
        {
            try
            {
                // Extract the properties from the dynamic dto
                var firstName = dto?.FirstName;
                var lastName = dto?.LastName;
                var course = dto?.Course;

                // Check if all required fields are provided
                if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName) || string.IsNullOrEmpty(course))
                {
                    return BadRequest(new { error = "Missing required fields: FirstName, LastName, or Course." });
                }

                // Simulate creating a new student with a unique ID
                var studentId = _nextId++;

                var studentData = new
                {
                    Id = studentId,
                    FirstName = firstName,
                    LastName = lastName,
                    Course = course
                };

                // Return the created student data
                return CreatedAtAction(nameof(GetHelloByName), new { name = firstName }, studentData);
            }
            catch (Exception ex)
            {
                // Return error response if an exception occurs
                return BadRequest(new { error = ex.Message });
            }
        }

        // PUT: Update student information
        [HttpPut("hello")]
        public IActionResult PutHello([FromBody] dynamic dto)
        {
            try
            {
                // Extract the properties from the dynamic dto
                var firstName = dto?.FirstName;
                var lastName = dto?.LastName;
                var course = dto?.Course;

                // Check if all required fields are provided
                if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName) || string.IsNullOrEmpty(course))
                {
                    return BadRequest(new { error = "Missing required fields: FirstName, LastName, or Course." });
                }

                // Simulate updating the student data
                var updatedStudent = new
                {
                    FirstName = firstName,
                    LastName = lastName,
                    Course = course,
                    Message = "Student information updated successfully!"
                };

                return Ok(JsonSerializer.Serialize(updatedStudent));
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        // DELETE: Delete student information
        [HttpDelete("hello")]
        public IActionResult DeleteHello([FromQuery] string query = null)
        {
            // Check if the query parameter is provided
            if (string.IsNullOrEmpty(query))
            {
                return BadRequest(new { error = "The query field is required." });
            }

            // Simulate deletion logic (in reality, you'd delete from the database)
            var response = new { data = $"Student with query '{query}' deleted" };
            return Ok(response);
        }
    }
}
