
using HnitThitMayKyaw.SupermarketPos.NLayer.Domain.Features.Category;
using Microsoft.AspNetCore.Mvc;

namespace HnitThitMayKyaw.SupermarketPos.NLayer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //testing
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;
        private readonly IConfiguration _configuration;

        public CategoryController(
            ICategoryService categoryService,
            IConfiguration configuration)
        {
            _categoryService = categoryService;
            _configuration = configuration;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var response = await _categoryService.GetAllAsync();
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var response = await _categoryService.GetByIdAsync(id);

            if (response == null)
            {
                return NotFound();
            }

            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateCategoryRequestModel requestModel)
        {
            var response = await _categoryService.CreateAsync(requestModel);
            return Ok(response);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id,
            CreateCategoryRequestModel requestModel)
        {
            var response = await _categoryService.UpdateAsync(id, requestModel);

            if (response == null)
            {
                return NotFound();
            }

            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _categoryService.DeleteAsync(id);

            if (response == null)
            {
                return NotFound();
            }

            return Ok("Deleted");
        }
    }
}
