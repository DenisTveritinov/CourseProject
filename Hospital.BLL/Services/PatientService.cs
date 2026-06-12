using Hospital.BLL.DTOs;
using Hospital.BLL.DTOs.Filters;
using Hospital.BLL.Exceptions;
using Hospital.BLL.Mapping;
using Hospital.BLL.Services.Interfaces;
using Hospital.DAL.Repositories;

namespace Hospital.BLL.Services
{
    public class PatientService : IPatientService
    {
        private readonly IUnitOfWork _unitOfWork;

        public PatientService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<PatientDTO>> GetAllAsync(PatientFilterDTO filter)
        {
            var patients = await _unitOfWork.Patients.GetAllAsync();
            var query = patients.AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var search = filter.Search.Trim().ToLowerInvariant();
                query = query.Where(p =>
                    p.FirstName.ToLower().Contains(search) ||
                    p.LastName.ToLower().Contains(search) ||
                    p.PhoneNumber.ToLower().Contains(search));
            }

            query = filter.SortBy?.ToLowerInvariant() switch
            {
                "firstname" => filter.Descending ? query.OrderByDescending(p => p.FirstName) : query.OrderBy(p => p.FirstName),
                "phone" => filter.Descending ? query.OrderByDescending(p => p.PhoneNumber) : query.OrderBy(p => p.PhoneNumber),
                _ => filter.Descending ? query.OrderByDescending(p => p.LastName) : query.OrderBy(p => p.LastName)
            };

            return query.Select(p => p.ToDto()).ToList();
        }

        public async Task<PatientDTO> GetByIdAsync(int id)
        {
            var patient = await _unitOfWork.Patients.GetByIdAsync(id);
            return patient?.ToDto() ?? throw new HospitalException("Пацієнта з таким ID не знайдено.");
        }

        public async Task<PatientDTO> CreateAsync(PatientDTO patientDto)
        {
            ValidatePatient(patientDto);

            var patient = patientDto.ToEntity();
            await _unitOfWork.Patients.AddAsync(patient);
            await _unitOfWork.SaveChangesAsync();

            return patient.ToDto();
        }

        public async Task UpdateAsync(int id, PatientDTO patientDto)
        {
            ValidatePatient(patientDto);

            var patient = await _unitOfWork.Patients.GetByIdAsync(id)
                ?? throw new HospitalException("Пацієнта з таким ID не знайдено.");

            patient.FirstName = patientDto.FirstName.Trim();
            patient.LastName = patientDto.LastName.Trim();
            patient.PhoneNumber = patientDto.PhoneNumber.Trim();

            _unitOfWork.Patients.Update(patient);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var patient = await _unitOfWork.Patients.GetByIdAsync(id)
                ?? throw new HospitalException("Пацієнта з таким ID не знайдено.");

            var appointments = await _unitOfWork.Appointments.FindAsync(a => a.PatientId == id);
            if (appointments.Any())
            {
                throw new HospitalException("Неможливо видалити пацієнта, у якого є записи на прийом.");
            }

            _unitOfWork.Patients.Delete(patient);
            await _unitOfWork.SaveChangesAsync();
        }

        private static void ValidatePatient(PatientDTO patientDto)
        {
            if (string.IsNullOrWhiteSpace(patientDto.FirstName))
            {
                throw new HospitalException("Ім'я пацієнта не може бути порожнім.");
            }

            if (string.IsNullOrWhiteSpace(patientDto.LastName))
            {
                throw new HospitalException("Прізвище пацієнта не може бути порожнім.");
            }

            if (string.IsNullOrWhiteSpace(patientDto.PhoneNumber))
            {
                throw new HospitalException("Номер телефону пацієнта не може бути порожнім.");
            }
        }
    }
}
