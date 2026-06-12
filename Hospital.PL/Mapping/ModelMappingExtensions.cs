using Hospital.BLL.DTOs;
using Hospital.BLL.DTOs.Filters;
using Hospital.PL.Models.Requests;
using Hospital.PL.Models.Responses;

namespace Hospital.PL.Mapping
{
    public static class ModelMappingExtensions
    {

        public static DoctorFilterDTO ToFilterDto(this DoctorQueryParameters query) => new()
        {
            Search = query.Search,
            Specialization = query.Specialization,
            SortBy = query.SortBy,
            Descending = query.Descending
        };

        public static PatientFilterDTO ToFilterDto(this PatientQueryParameters query) => new()
        {
            Search = query.Search,
            SortBy = query.SortBy,
            Descending = query.Descending
        };

        public static AppointmentFilterDTO ToFilterDto(this AppointmentQueryParameters query) => new()
        {
            DoctorId = query.DoctorId,
            PatientId = query.PatientId,
            DateFrom = query.DateFrom,
            DateTo = query.DateTo,
            SortBy = query.SortBy,
            Descending = query.Descending
        };
        public static DoctorDTO ToDto(this CreateDoctorRequest request) => new()
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Specialization = request.Specialization
        };

        public static DoctorDTO ToDto(this UpdateDoctorRequest request, int id) => new()
        {
            Id = id,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Specialization = request.Specialization
        };

        public static DoctorResponse ToResponse(this DoctorDTO dto) => new()
        {
            Id = dto.Id,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Specialization = dto.Specialization
        };

        public static PatientDTO ToDto(this CreatePatientRequest request) => new()
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            PhoneNumber = request.PhoneNumber
        };

        public static PatientDTO ToDto(this UpdatePatientRequest request, int id) => new()
        {
            Id = id,
            FirstName = request.FirstName,
            LastName = request.LastName,
            PhoneNumber = request.PhoneNumber
        };

        public static PatientResponse ToResponse(this PatientDTO dto) => new()
        {
            Id = dto.Id,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            PhoneNumber = dto.PhoneNumber
        };

        public static AppointmentDTO ToDto(this CreateAppointmentRequest request) => new()
        {
            AppointmentDate = request.AppointmentDate,
            Notes = request.Notes ?? string.Empty,
            DoctorId = request.DoctorId,
            PatientId = request.PatientId
        };

        public static AppointmentResponse ToResponse(this AppointmentDTO dto) => new()
        {
            Id = dto.Id,
            AppointmentDate = dto.AppointmentDate,
            Notes = dto.Notes,
            DoctorId = dto.DoctorId,
            PatientId = dto.PatientId
        };

        public static HospitalInfoResponse ToResponse(this HospitalInfoDTO dto) => new()
        {
            Name = dto.Name,
            Address = dto.Address,
            PhoneNumber = dto.PhoneNumber,
            WorkingHours = dto.WorkingHours
        };

        public static MedicalServiceResponse ToResponse(this MedicalServiceDTO dto) => new()
        {
            Id = dto.Id,
            Name = dto.Name,
            Description = dto.Description
        };
    }
}
