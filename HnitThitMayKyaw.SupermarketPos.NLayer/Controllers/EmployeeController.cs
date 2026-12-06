using HnitThitMayKyaw.SupermarketPos.NLayer.Domain.Features.Category;
using HnitThitMayKyaw.SupermarketPos.NLayer.Domain.Features.EmployeeFeature;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HnitThitMayKyaw.SupermarketPos.NLayer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpGet]
        public async Task<IActionResult> GetEmployees()
        {
            var response = await _employeeService.GetEmployeeList();
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployee(int id)
        {
            var response = await _employeeService.GetEmoployeeById(id);
            if (response == null)
            {
                return NotFound();
            }
            return Ok(response);
        }

        [HttpPost]
        public IActionResult CreateEmployee(EmployeeRequestModel requestModel)
        {
            var reponse = _employeeService.CreateEmployee(requestModel);
            return Ok(reponse);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateEmployee(EmployeeRequestModel requestModel, int id)
        {
            var reponse = _employeeService.UpdateEmployee(requestModel, id);
            if (reponse == null)
            {
                return NotFound();
            }
            return Ok(reponse);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteEmployee(int id)
        {
            var response = _employeeService.DeleteEmployee(id);
            if (response == null)
            {
                return NotFound();
            }
            return Ok(response);
        }
    }
}
