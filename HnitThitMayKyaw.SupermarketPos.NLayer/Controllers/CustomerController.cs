using HnitThitMayKyaw.SupermarketPos.NLayer.Domain.Features.CustomerFeature;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HnitThitMayKyaw.SupermarketPos.NLayer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService  _customerServices;
        private readonly IConfiguration _configuration;

        public CustomerController(ICustomerService customerServices, IConfiguration configuration)
        {
            _customerServices = customerServices;
            _configuration = configuration;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var testingValue =_configuration.GetSection("Testing").Value;
            var response = await _customerServices.GetAllAsync();
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var response = await _customerServices.GetByIdAsync(id);
            if (response == null)
            {
                return NotFound();
            }
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CustomerRequestModel requestModel)
        {
            var response = await _customerServices.CreateAsync(requestModel);
            if (response == null)
            {
                return BadRequest();
            }
            return Ok(response);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CustomerRequestModel requestModel)
        {
            var response = await _customerServices.UpdateAsync(id, requestModel);
            if (response == null)
            {
                return BadRequest();
            }
            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _customerServices.DeleteAsync(id);
            if (result == null)
            {
                return NotFound();
            }

            return Ok("Deleted");
        }
    }
}
