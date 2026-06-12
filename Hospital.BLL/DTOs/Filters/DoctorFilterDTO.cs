namespace Hospital.BLL.DTOs.Filters
{
    public class DoctorFilterDTO
    {
        public string? Search { get; set; }
        public string? Specialization { get; set; }
        public string? SortBy { get; set; }
        public bool Descending { get; set; }
    }
}
