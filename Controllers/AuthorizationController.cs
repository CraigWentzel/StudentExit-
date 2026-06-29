using Microsoft.AspNetCore.Mvc;
using StudentExit.Data;
using StudentExit.Models;
using System.Collections.Generic;
using System.Linq;

namespace StudentExit.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthorizationController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthorizationController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /api/authorization
        [HttpGet]
        public IActionResult GetAuthorizations()
        {
            List<Authorization> authorizations = _context.Authorizations.ToList();
            return Ok(authorizations);
        }

        // POST: /api/authorization
        [HttpPost]
        public IActionResult CreateAuthorization([FromBody] Authorization authorization)
        {
            bool studentExists = _context.Students.Any(s => s.Id == authorization.StudentId);
            if (!studentExists)
            {
                return NotFound($"No student found with Id {authorization.StudentId}.");
            }

            if (authorization.EndTime <= authorization.StartTime)
            {
                return BadRequest("EndTime must be after StartTime.");
            }

            _context.Authorizations.Add(authorization);
            _context.SaveChanges();
            return Ok(authorization);
        }

        // PUT: /api/authorization/{id}
        [HttpPut("{id}")]
        public IActionResult UpdateAuthorization(int id, [FromBody] Authorization updatedAuthorization)
        {
            Authorization? authorization = _context.Authorizations.FirstOrDefault(a => a.Id == id);
            if (authorization == null)
            {
                return NotFound();
            }

            bool studentExists = _context.Students.Any(s => s.Id == updatedAuthorization.StudentId);
            if (!studentExists)
            {
                return NotFound($"No student found with Id {updatedAuthorization.StudentId}.");
            }

            if (updatedAuthorization.EndTime <= updatedAuthorization.StartTime)
            {
                return BadRequest("EndTime must be after StartTime.");
            }

            authorization.StudentId = updatedAuthorization.StudentId;
            authorization.ApproverId = updatedAuthorization.ApproverId;
            authorization.StartTime = updatedAuthorization.StartTime;
            authorization.EndTime = updatedAuthorization.EndTime;

            _context.SaveChanges();
            return Ok(authorization);
        }

        // DELETE: /api/authorization/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteAuthorization(int id)
        {
            Authorization? authorization = _context.Authorizations.FirstOrDefault(a => a.Id == id);
            if (authorization == null)
            {
                return NotFound();
            }

            _context.Authorizations.Remove(authorization);
            _context.SaveChanges();
            return NoContent();
        }
    }
}