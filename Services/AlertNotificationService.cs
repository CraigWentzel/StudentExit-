using StudentExit.Models;

namespace StudentExit.Services
{
    public interface IAlertNotificationService
    {
        void Notify(Alert alert, Student student);
    }

    public class LoggingAlertNotificationService : IAlertNotificationService
    {
        private readonly ILogger<LoggingAlertNotificationService> _logger;

        public LoggingAlertNotificationService(ILogger<LoggingAlertNotificationService> logger)
        {
            _logger = logger;
        }

        public void Notify(Alert alert, Student student)
        {
            _logger.LogWarning(
                "ALERT: {StudentName} ({QRCode}) triggered an unauthorized exit at gate {GateId} on {Timestamp:u}. Reason: {Reason}",
                student.Name, student.QRCode, alert.GateId, alert.Timestamp, alert.Reason);
        }
    }
}