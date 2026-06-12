namespace Hospital.PL.Models.Responses
{
    public class AppointmentResponse
    {
        public int Id { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string Notes { get; set; } = string.Empty;
        public int DoctorId { get; set; }
        public int PatientId { get; set; }
    }
}
