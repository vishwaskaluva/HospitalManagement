using HospitalManagemnt.Models;

namespace HospitalManagemnt.ViewModels;

public class PatientSearchViewModel
{
    public string SearchTerm { get; set; } = string.Empty;
    public List<Patient> Patients { get; set; } = new();
}