namespace HospitalManagemnt.Models;

public class ReceiptRecord
{
    public string ReceiptNumber { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime PaymentDate { get; set; }
}