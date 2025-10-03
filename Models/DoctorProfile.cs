namespace MediConnect.Models
{
    public class DoctorProfile
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Specialty { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string PracticeName { get; set; } = string.Empty;
    }
}
