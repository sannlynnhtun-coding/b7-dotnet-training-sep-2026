using Sep2026.GameShop.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using Microsoft.EntityFrameworkCore;
using Sep2026.GameShop.Domain.Models;
using Sep2026.GameShop.Domain.Utils;
using Sep2026.GameShop.Database.GameShopAppDbContext;
using Sep2026.GameShop.Domain.Features.GameConsoleCategoryFeature;
using Sep2026.GameShop.Api.Controllers;

namespace Sep2026.GameShop.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConsoleCategoriesController : ControllerBase
    {
        private readonly IGameConsoleCategoryService _gameConsoleCategoryService;
        public ConsoleCategoriesController(IGameConsoleCategoryService gameConsoleCategoryService)
        {
            _gameConsoleCategoryService = gameConsoleCategoryService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllConsoleCategories()
        {
            var categories = await _gameConsoleCategoryService.GetAllGameConsoleCategoriesAsync();
            return Ok(categories);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetConsoleCategoryById(int id)
        {
            var category = await _gameConsoleCategoryService.GetGameConsoleCategoryByIdAsync(id);
            if (category is null)
            {
                return NotFound();
            }

            return Ok(category);
        }

        [HttpPost]
        public async Task<IActionResult> CreateConsoleCategory(ConsoleCategoryModel.CreateRequest createRequest)
        {
            try
            {
                var response = await _gameConsoleCategoryService.CreateCosoleCategoryAsync(createRequest);
                return Ok(response);

            }
            catch (GameShopServiceException ex)
            {
                return ex.ToActionResult();

            }
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateCategory(int id, ConsoleCategoryModel.UpdateRequest updateRequest)
        {
            try
            {
                var response = await _gameConsoleCategoryService.UpdateConsoleCategoryAsync(id, updateRequest);
                return Ok(response);
            }
            catch (GameShopServiceException ex)
            {
                return ex.ToActionResult();
            }
        }
        //delete
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id, [FromQuery] bool isHardDelete = false)
        {
            try
            {
                await _gameConsoleCategoryService.DeleteConsoleCategoryAsync(id, isHardDelete);
                return Ok("Successfully deleted");
            }
            catch (GameShopServiceException ex)
            {
                return ex.ToActionResult();
            }

        }
    }
}
