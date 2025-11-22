using ProMediPractice.Models;

namespace ProMediPractice.ViewModels
{
    public class HomeVM
    {
        public IEnumerable<SurgeryDepartments> SurgeryDepartments { get; set; }
        public IEnumerable<PatientFeedBacks> PatientFeedBacks { get; set; }
    }
}