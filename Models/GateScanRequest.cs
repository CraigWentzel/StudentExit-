namespace StudentExit.Models
{
    public class GateScanRequest
    {
        public string QRCode { get; set; } = string.Empty;
        public string GateId { get; set; } = string.Empty;
        public DateTime? Timestamp { get; set; } // optional override for testing; defaults to server time
    }
}