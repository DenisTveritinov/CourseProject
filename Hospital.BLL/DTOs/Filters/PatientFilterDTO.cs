namespace Hospital.BLL.DTOs.Filters
{
    public class PatientFilterDTO
    {
        public string? Search { get; set; }
        public string? SortBy { get; set; }
        public bool Descending { get; set; }
    }
}
