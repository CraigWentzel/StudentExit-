using Microsoft.AspNetCore.Mvc;
using StudentExit.Data;
using StudentExit.Models;
using System.Collections.Generic;
using System.Linq;

namespace StudentExit.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AlertController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AlertController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /api/alert
        [HttpGet]
        public IActionResult GetAlerts()
        {
            List<Alert> alerts = _context.Alerts.ToList();
            return Ok(alerts);
        }

        // GET: /api/alert/{id}
        [HttpGet("{id}")]
        public IActionResult GetAlert(int id)
        {
            Alert? alert = _context.Alerts.FirstOrDefault(a => a.Id == id);
            if (alert == null)
            {
                return NotFound();
            }
            return Ok(alert);
        }

        // DELETE: /api/alert/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteAlert(int id)
        {
            Alert? alert = _context.Alerts.FirstOrDefault(a => a.Id == id);
            if (alert == null)
            {
                return NotFound();
            }

            _context.Alerts.Remove(alert);
            _context.SaveChanges();
            return NoContent();
        }
    }
}
