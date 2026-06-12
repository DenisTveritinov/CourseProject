namespace Hospital.BLL.DTOs.Filters
{
    public class AppointmentFilterDTO
    {
        public int? DoctorId { get; set; }
        public int? PatientId { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public string? SortBy { get; set; }
        public bool Descending { get; set; }
    }
}
