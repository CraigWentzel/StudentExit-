using Microsoft.AspNetCore.Mvc;
using StudentExit.Data;
using StudentExit.Models;
using StudentExit.Services;
using System;
using System.Linq;

namespace StudentExit.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GateController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IAlertNotificationService _notifier;

        public GateController(AppDbContext context, IAlertNotificationService notifier)
        {
            _context = context;
            _notifier = notifier;
        }

        // GET: /api/gate/students
        [HttpGet("students")]
        public IActionResult GetStudents()
        {
            List<Student> students = _context.Students.ToList();
            return Ok(students);
        }

        // POST: /api/gate/scan
        [HttpPost("scan")]
        public IActionResult Scan([FromBody] GateScanRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.QRCode))
            {
                return BadRequest("QRCode is required.");
            }

            Student? student = _context.Students
                .FirstOrDefault(s => s.QRCode == request.QRCode);

            if (student == null)
            {
                return NotFound($"No student found for QR code '{request.QRCode}'.");
            }

            DateTime timestamp = request.Timestamp ?? DateTime.Now;
            bool isAuthorized = _context.Authorizations
                .Where(a => a.StudentId == student.Id)
                .AsEnumerable()
                .Any(a => AuthorizationChecker.IsWithinWindow(timestamp, a.StartTime, a.EndTime));

            var scan = new Scan
            {
                StudentId = student.Id,
                GateId = request.GateId,
                Timestamp = timestamp,
                Status = isAuthorized ? "Authorized" : "Unauthorized"
            };
            _context.Scans.Add(scan);

            Alert? alert = null;
            if (!isAuthorized)
            {
                alert = new Alert
                {
                    StudentId = student.Id,
                    GateId = request.GateId,
                    Timestamp = timestamp,
                    Reason = "Unauthorized exit attempt"
                };
                _context.Alerts.Add(alert);
            }

            _context.SaveChanges();

            if (alert != null)
            {
                _notifier.Notify(alert, student);
            }

            return Ok(new
            {
                scanId = scan.Id,
                studentId = student.Id,
                studentName = student.Name,
                status = scan.Status,
                gateId = scan.GateId,
                timestamp = scan.Timestamp,
                alertCreated = alert != null
            });
        }
    }
}