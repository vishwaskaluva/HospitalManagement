using HospitalManagemnt.Models;

namespace HospitalManagemnt.ViewModels;

public class PatientDetailsViewModel
{
    public string SearchTerm { get; set; } = string.Empty;
    public int? MinAge { get; set; }
    public int? MaxAge { get; set; }
    public List<Patient> Patients { get; set; } = new();
}