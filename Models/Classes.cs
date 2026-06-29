using System.Collections.Generic;

namespace StudentExit.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string QRCode { get; set; } = string.Empty;

        // Navigation properties
        public List<Authorization> Authorizations { get; set; } = new List<Authorization>();
        public List<Scan> Scans { get; set; } = new List<Scan>();
        public List<Alert> Alerts { get; set; } = new List<Alert>();
    }

    public class Authorization
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int ApproverId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

        public Student? Student { get; set; } = null!;
    }

    public class Scan
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string GateId { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
        public string Status { get; set; } = string.Empty;

        // Navigation property
        public Student? Student { get; set; } = null!;
    }

    public class Alert
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string GateId { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
        public string Reason { get; set; } = string.Empty;

        // Navigation property
        public Student? Student { get; set; } = null!;
    }
  

}
