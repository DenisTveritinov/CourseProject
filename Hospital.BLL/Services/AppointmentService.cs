using Hospital.BLL.DTOs;
using Hospital.BLL.DTOs.Filters;
using Hospital.BLL.Exceptions;
using Hospital.BLL.Mapping;
using Hospital.BLL.Services.Interfaces;
using Hospital.DAL.Repositories;

namespace Hospital.BLL.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AppointmentService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<AppointmentDTO>> GetAllAppointmentsAsync(AppointmentFilterDTO filter)
        {
            var appointments = await _unitOfWork.Appointments.GetAllAsync();
            var query = appointments.AsQueryable();

            if (filter.DoctorId.HasValue)
            {
                query = query.Where(a => a.DoctorId == filter.DoctorId.Value);
            }

            if (filter.PatientId.HasValue)
            {
                query = query.Where(a => a.PatientId == filter.PatientId.Value);
            }

            if (filter.DateFrom.HasValue)
            {
                query = query.Where(a => a.AppointmentDate >= filter.DateFrom.Value);
            }

            if (filter.DateTo.HasValue)
            {
                query = query.Where(a => a.AppointmentDate <= filter.DateTo.Value);
            }

            query = filter.SortBy?.ToLowerInvariant() switch
            {
                "doctor" => filter.Descending ? query.OrderByDescending(a => a.DoctorId) : query.OrderBy(a => a.DoctorId),
                "patient" => filter.Descending ? query.OrderByDescending(a => a.PatientId) : query.OrderBy(a => a.PatientId),
                _ => filter.Descending ? query.OrderByDescending(a => a.AppointmentDate) : query.OrderBy(a => a.AppointmentDate)
            };

            return query.Select(a => a.ToDto()).ToList();
        }

        public async Task<AppointmentDTO> CreateAppointmentAsync(AppointmentDTO appointmentDto)
        {
            if (appointmentDto.AppointmentDate <= DateTime.Now)
            {
                throw new HospitalException("Дата прийому повинна бути у майбутньому.");
            }

            var doctor = await _unitOfWork.Doctors.GetByIdAsync(appointmentDto.DoctorId);
            if (doctor == null)
            {
                throw new HospitalException("Лікаря з таким ID не знайдено.");
            }

            var patient = await _unitOfWork.Patients.GetByIdAsync(appointmentDto.PatientId);
            if (patient == null)
            {
                throw new HospitalException("Пацієнта з таким ID не знайдено.");
            }

            var doctorAppointments = await _unitOfWork.Appointments.FindAsync(a =>
                a.DoctorId == appointmentDto.DoctorId &&
                a.AppointmentDate == appointmentDto.AppointmentDate);

            if (doctorAppointments.Any())
            {
                throw new HospitalException("Цей час у лікаря вже зайнятий.");
            }

            var patientAppointments = await _unitOfWork.Appointments.FindAsync(a =>
                a.PatientId == appointmentDto.PatientId &&
                a.AppointmentDate == appointmentDto.AppointmentDate);

            if (patientAppointments.Any())
            {
                throw new HospitalException("Пацієнт вже має запис на цей час.");
            }

            var appointment = appointmentDto.ToEntity();
            await _unitOfWork.Appointments.AddAsync(appointment);
            await _unitOfWork.SaveChangesAsync();

            return appointment.ToDto();
        }

        public async Task CancelAppointmentAsync(int id)
        {
            var appointment = await _unitOfWork.Appointments.GetByIdAsync(id)
                ?? throw new HospitalException("Запис на прийом з таким ID не знайдено.");

            _unitOfWork.Appointments.Delete(appointment);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
