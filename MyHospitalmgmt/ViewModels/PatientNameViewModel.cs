using HospitalManagemnt.Models;

namespace HospitalManagemnt.ViewModels;

public class PatientNameViewModel
{
    public string SearchTerm { get; set; } = string.Empty;
    public List<Patient> Patients { get; set; } = new();
}