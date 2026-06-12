using Hospital.BLL.Services.Interfaces;
using Hospital.PL.Mapping;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hospital.PL.Controllers
{
    [ApiController]
    [Route("api/hospital-info")]
    public class HospitalInfoController : ControllerBase
    {
        private readonly IHospitalInfoService _hospitalInfoService;

        public HospitalInfoController(IHospitalInfoService hospitalInfoService)
        {
            _hospitalInfoService = hospitalInfoService;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult GetInfo()
        {
            return Ok(_hospitalInfoService.GetHospitalInfo().ToResponse());
        }

        [HttpGet("services")]
        [AllowAnonymous]
        public IActionResult GetServices()
        {
            var services = _hospitalInfoService.GetMedicalServices().Select(s => s.ToResponse());
            return Ok(services);
        }
    }
}
