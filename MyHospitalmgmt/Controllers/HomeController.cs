using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using HospitalManagemnt.Models;
using HospitalManagemnt.ViewModels;

namespace HospitalManagemnt.Controllers;

public class HomeController : Controller
{
    private const string HospitalWhatsAppNumber = "+919985488548";

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult PatientDetails(string? searchTerm, int? minAge, int? maxAge)
    {
        var patients = GetPatients().AsEnumerable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            patients = patients.Where(patient =>
                patient.PatientId.ToString().Contains(term, StringComparison.OrdinalIgnoreCase) ||
                patient.FirstName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                patient.LastName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                $"{patient.FirstName} {patient.LastName}".Contains(term, StringComparison.OrdinalIgnoreCase) ||
                patient.Phone.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (minAge.HasValue)
        {
            patients = patients.Where(patient => patient.Age >= minAge.Value);
        }

        if (maxAge.HasValue)
        {
            patients = patients.Where(patient => patient.Age <= maxAge.Value);
        }

        var model = new PatientDetailsViewModel
        {
            SearchTerm = searchTerm ?? string.Empty,
            MinAge = minAge,
            MaxAge = maxAge,
            Patients = patients.OrderBy(patient => patient.PatientId).ToList()
        };

        return View(model);
    }

    public IActionResult PatientName(string? searchTerm)
    {
        return RedirectToAction(nameof(PatientSearch), new { searchTerm });
    }

    public IActionResult PatientSearch(string? searchTerm)
    {
        var patients = GetPatients().AsEnumerable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            patients = patients.Where(patient =>
                patient.FirstName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                patient.LastName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                $"{patient.FirstName} {patient.LastName}".Contains(term, StringComparison.OrdinalIgnoreCase) ||
                patient.Phone.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        var model = new PatientSearchViewModel
        {
            SearchTerm = searchTerm ?? string.Empty,
            Patients = patients.OrderBy(patient => patient.FirstName).ToList()
        };

        return View(model);
    }

    public IActionResult AppointmentsBooking()
    {
        return View();
    }

    public IActionResult Receipt(string? PatientSearch, string? department, string? status)
    {
        var whatsappNumber = new string(HospitalWhatsAppNumber.Where(char.IsDigit).ToArray());
        var allReceipts = GetReceipts();
        var receipts = allReceipts.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(PatientSearch))
        {
            var term = PatientSearch.Trim();
            receipts = receipts.Where(receipt =>
                receipt.PatientName.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(department))
        {
            var term = department.Trim();
            receipts = receipts.Where(receipt =>
                receipt.Department.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            var term = status.Trim();
            receipts = receipts.Where(receipt =>
                receipt.Status.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        var filteredReceipts = receipts
            .OrderByDescending(receipt => receipt.PaymentDate)
            .ThenBy(receipt => receipt.ReceiptNumber)
            .ToList();

        var model = new ReceiptViewModel
        {
            PatientName = PatientSearch ?? string.Empty,
            Department = department ?? string.Empty,
            Status = status ?? string.Empty,
            WhatsAppDisplayNumber = HospitalWhatsAppNumber,
            WhatsAppNumber = whatsappNumber,
            Receipts = filteredReceipts,
            ResultCount = filteredReceipts.Count,
            PaidCount = filteredReceipts.Count(receipt =>
                receipt.Status.Equals("Paid", StringComparison.OrdinalIgnoreCase)),
            PendingCount = filteredReceipts.Count(receipt =>
                receipt.Status.Equals("Pending", StringComparison.OrdinalIgnoreCase)),
            TotalAmount = filteredReceipts.Sum(receipt => receipt.Amount),
            LatestReceiptNumber = filteredReceipts.FirstOrDefault()?.ReceiptNumber ?? "N/A"
        };

        return View(model);
    }

    public IActionResult Reports()
    {
        return View(GetReports());
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    private static List<Patient> GetPatients() =>
    [
        new Patient { PatientId = 1001, FirstName = "Riya", LastName = "Thomas", Age = 29, Phone = "555-0101" },
        new Patient { PatientId = 1002, FirstName = "Arun", LastName = "Kumar", Age = 42, Phone = "555-0102" },
        new Patient { PatientId = 1003, FirstName = "Meera", LastName = "Nair", Age = 35, Phone = "555-0103" },
        new Patient { PatientId = 1004, FirstName = "David", LastName = "Joseph", Age = 51, Phone = "555-0104" },
        new Patient { PatientId = 1005, FirstName = "Farah", LastName = "Khan", Age = 44, Phone = "555-0105" },
        new Patient { PatientId = 1006, FirstName = "John", LastName = "Mathew", Age = 33, Phone = "555-0106" }
    ];

    private static List<ReceiptRecord> GetReceipts() =>
    [
        new ReceiptRecord { ReceiptNumber = "HSP-RCPT-031", PatientName = "Riya Thomas", Department = "Cardiology", Amount = 420.00m, Status = "Paid", PaymentDate = new DateTime(2026, 3, 10) },
        new ReceiptRecord { ReceiptNumber = "HSP-RCPT-032", PatientName = "Arun Kumar", Department = "Orthopedics", Amount = 275.00m, Status = "Paid", PaymentDate = new DateTime(2026, 3, 10) },
        new ReceiptRecord { ReceiptNumber = "HSP-RCPT-033", PatientName = "Meera Nair", Department = "Neurology", Amount = 610.00m, Status = "Pending", PaymentDate = new DateTime(2026, 3, 9) },
        new ReceiptRecord { ReceiptNumber = "HSP-RCPT-034", PatientName = "David Joseph", Department = "General Medicine", Amount = 180.00m, Status = "Paid", PaymentDate = new DateTime(2026, 3, 9) },
        new ReceiptRecord { ReceiptNumber = "HSP-RCPT-035", PatientName = "Farah Khan", Department = "Pediatrics", Amount = 350.00m, Status = "Pending", PaymentDate = new DateTime(2026, 3, 8) }
    ];

    private static List<ReportSummary> GetReports() =>
    [
        new ReportSummary { ReportName = "Daily Admissions", Period = "Today", Value = "12 Patients", Status = "Completed" },
        new ReportSummary { ReportName = "Billing Summary", Period = "This Week", Value = "₹8,450.00", Status = "Updated" },
        new ReportSummary { ReportName = "Pending Bills", Period = "Current", Value = "9 Bills", Status = "Attention Needed" },
        new ReportSummary { ReportName = "Insurance Claims", Period = "This Month", Value = "24 Claims", Status = "Submitted" }
    ];
}
