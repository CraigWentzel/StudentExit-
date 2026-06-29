using Microsoft.AspNetCore.Mvc;
using StudentExit.Data;
using StudentExit.Models;
using System.Collections.Generic;
using System.Linq;

namespace StudentExit.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StudentController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /api/student
        [HttpGet]
        public IActionResult GetStudents()
        {
            List<Student> students = _context.Students.ToList();
            return Ok(students);
        }

        // GET: /api/student/{id}
        [HttpGet("{id}")]
        public IActionResult GetStudent(int id)
        {
            Student? student = _context.Students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                return NotFound();
            }
            return Ok(student);
        }

        // POST: /api/student
        [HttpPost]
        public IActionResult CreateStudent([FromBody] Student student)
        {
            bool duplicateQRCode = _context.Students.Any(s => s.QRCode == student.QRCode);
            if (duplicateQRCode)
            {
                return Conflict($"A student with QR code '{student.QRCode}' already exists.");
            }

            _context.Students.Add(student);
            _context.SaveChanges();
            return Ok(student);
        }

        // PUT: /api/student/{id}
        [HttpPut("{id}")]
        public IActionResult UpdateStudent(int id, [FromBody] Student updatedStudent)
        {
            Student? student = _context.Students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                return NotFound();
            }

            bool duplicateQRCode = _context.Students.Any(s => s.QRCode == updatedStudent.QRCode && s.Id != id);
            if (duplicateQRCode)
            {
                return Conflict($"A student with QR code '{updatedStudent.QRCode}' already exists.");
            }

            student.Name = updatedStudent.Name;
            student.QRCode = updatedStudent.QRCode;

            _context.SaveChanges();
            return Ok(student);
        }

        // DELETE: /api/student/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            Student? student = _context.Students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                return NotFound();
            }

            _context.Students.Remove(student);
            _context.SaveChanges();
            return NoContent();
        }
    }
}