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
        public async Task<IActionResult> CreateEmployee(EmployeeRequestModel requestModel)
        {
            var response = await _employeeService.CreateEmployee(requestModel);

            return Ok(response);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(EmployeeRequestModel requestModel, int id)
        {
            var response = await _employeeService.UpdateEmployee(requestModel, id);
            if (response is null)
            {
                return NotFound();
            }

            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var response = await _employeeService.DeleteEmployee(id);
            if (response is null)
            {
                return NotFound();
            }

            return Ok(response);
        }
    }
}
