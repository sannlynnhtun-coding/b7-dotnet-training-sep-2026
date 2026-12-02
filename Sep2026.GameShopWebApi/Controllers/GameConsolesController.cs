using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Sep2026.GameShopWebApi.Domain.Models;
using Sep2026.GameShopWebApi.Utils;
using Sep2026.GameShopWebApi.Database.GameShopAppDbContext;
using Sep2026.GameShopWebApi.Domain.Features.GameFeature;
using Sep2026.GameShopWebApi.Domain.Features.GameConsoleFeature;

namespace Sep2026.GameShopWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GameConsolesController : ControllerBase
    {
        private readonly GameShopAppDbContext _db;
        private readonly IGameConsoleService _gameConsoleService;

        public GameConsolesController(GameShopAppDbContext gameShopAppDbContext, IGameConsoleService gameConsoleService)
        {
            _db = gameShopAppDbContext;
            _gameConsoleService = gameConsoleService;
        }


        //view all 
        [HttpGet]
        public async Task<IActionResult> AllGameConsoles()
        {
            List<GameConsoleModel.Response> gameConsoles = await _gameConsoleService.GetallGameConsolesAsync();
            return Ok(gameConsoles);
        }

        //get by Id
        [HttpGet("{id}")]
        public async Task<IActionResult> GetGameConsoleById(int id)
        {
            try 
            {   
                GameConsoleModel.Response gameConsole = await _gameConsoleService.GetGameConsoleByIdAsync(id);
                return Ok(gameConsole);
            }
            catch (GameConsoleServiceFailureException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateGameConsole(GameConsoleModel.CreateRequest createRequest)
        {
            try 
            {
                GameConsoleModel.Response response = await _gameConsoleService.CreateGameConsoleAsync(createRequest);
                return Ok(response);
            }
            catch (GameConsoleServiceFailureException ex)
            {
                return BadRequest(ex.Message);
            }

        }

        //update
        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateGameConsole(int id , GameConsoleModel.UpdateRequest updateRequest)
        {
            try 
            {
                GameConsoleModel.Response response = await _gameConsoleService.UpdateGameConsoleAsync(id, updateRequest);
                return Ok(response);
            }
            catch (GameConsoleServiceFailureException ex)
            {
                return NotFound(ex.Message);
            }
        }

        //delete (default soft delete )
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGameConsole(int id , [FromQuery] bool isHardDelete = false)
        {
           try 
            {
                await _gameConsoleService.DeleteGameConsoleAsync(id, isHardDelete);
                return Ok("Game console deleted successfully.");
            }
            catch (GameConsoleServiceFailureException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}