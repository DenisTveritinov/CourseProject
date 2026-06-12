namespace Hospital.PL.Models.Requests
{
    public class DoctorQueryParameters
    {
        public string? Search { get; set; }
        public string? Specialization { get; set; }
        public string? SortBy { get; set; }
        public bool Descending { get; set; }
    }
}
