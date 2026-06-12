using Hospital.BLL.DTOs;

namespace Hospital.BLL.Services.Interfaces
{
    public interface IHospitalInfoService
    {
        HospitalInfoDTO GetHospitalInfo();
        IEnumerable<MedicalServiceDTO> GetMedicalServices();
    }
}
