using Hospital.BLL.DTOs;
using Hospital.DAL.Entities;

namespace Hospital.BLL.Mapping
{
    public static class HospitalMapper
    {
        public static DoctorDTO ToDto(this Doctor doctor) => new()
        {
            Id = doctor.Id,
            FirstName = doctor.FirstName,
            LastName = doctor.LastName,
            Specialization = doctor.Specialization
        };

        public static Doctor ToEntity(this DoctorDTO doctorDto) => new()
        {
            Id = doctorDto.Id,
            FirstName = doctorDto.FirstName.Trim(),
            LastName = doctorDto.LastName.Trim(),
            Specialization = doctorDto.Specialization.Trim()
        };

        public static PatientDTO ToDto(this Patient patient) => new()
        {
            Id = patient.Id,
            FirstName = patient.FirstName,
            LastName = patient.LastName,
            PhoneNumber = patient.PhoneNumber
        };

        public static Patient ToEntity(this PatientDTO patientDto) => new()
        {
            Id = patientDto.Id,
            FirstName = patientDto.FirstName.Trim(),
            LastName = patientDto.LastName.Trim(),
            PhoneNumber = patientDto.PhoneNumber.Trim()
        };

        public static AppointmentDTO ToDto(this Appointment appointment) => new()
        {
            Id = appointment.Id,
            AppointmentDate = appointment.AppointmentDate,
            Notes = appointment.Notes,
            DoctorId = appointment.DoctorId,
            PatientId = appointment.PatientId
        };

        public static Appointment ToEntity(this AppointmentDTO appointmentDto) => new()
        {
            Id = appointmentDto.Id,
            AppointmentDate = appointmentDto.AppointmentDate,
            Notes = appointmentDto.Notes.Trim(),
            DoctorId = appointmentDto.DoctorId,
            PatientId = appointmentDto.PatientId
        };
    }
}
