using HospitalManagemnt.Models;

namespace HospitalManagemnt.ViewModels;

public class ReceiptViewModel
{
    public string PatientName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string WhatsAppNumber { get; set; } = string.Empty;
    public string WhatsAppDisplayNumber { get; set; } = string.Empty;
    public List<ReceiptRecord> Receipts { get; set; } = new();
    public int ResultCount { get; set; }
    public int PaidCount { get; set; }
    public int PendingCount { get; set; }
    public decimal TotalAmount { get; set; }
    public string LatestReceiptNumber { get; set; } = "N/A";
}