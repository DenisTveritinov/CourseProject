using Hospital.DAL.Entities;

namespace Hospital.DAL.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly HospitalDbContext _context;
        private IRepository<Doctor> _doctors;
        private IRepository<Patient> _patients;
        private IRepository<Appointment> _appointments;

        public UnitOfWork(HospitalDbContext context)
        {
            _context = context;
        }

        public IRepository<Doctor> Doctors => _doctors ??= new Repository<Doctor>(_context);
        public IRepository<Patient> Patients => _patients ??= new Repository<Patient>(_context);
        public IRepository<Appointment> Appointments => _appointments ??= new Repository<Appointment>(_context);

        public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();

        public void Dispose() => _context.Dispose();
    }
}