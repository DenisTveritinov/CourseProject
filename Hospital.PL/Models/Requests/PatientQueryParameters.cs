namespace Hospital.PL.Models.Requests
{
    public class PatientQueryParameters
    {
        public string? Search { get; set; }
        public string? SortBy { get; set; }
        public bool Descending { get; set; }
    }
}
