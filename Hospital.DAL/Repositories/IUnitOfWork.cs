using Hospital.DAL.Entities;

namespace Hospital.DAL.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<Doctor> Doctors { get; }
        IRepository<Patient> Patients { get; }
        IRepository<Appointment> Appointments { get; }
        Task<int> SaveChangesAsync();
    }
}