namespace Hospital.PL.Models.Requests
{
    public class AppointmentQueryParameters
    {
        public int? DoctorId { get; set; }
        public int? PatientId { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public string? SortBy { get; set; }
        public bool Descending { get; set; }
    }
}
