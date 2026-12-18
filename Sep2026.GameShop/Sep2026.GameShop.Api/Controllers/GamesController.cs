using Sep2026.GameShop.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sep2026.GameShop.Domain.Models;
using Sep2026.GameShop.Domain.Utils;
using Sep2026.GameShop.Database.GameShopAppDbContext;
using Sep2026.GameShop.Domain.Features.GameFeature;
using Sep2026.GameShop.Api.Controllers;

namespace Sep2026.GameShop.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GamesController : ControllerBase
    {
        private readonly IGameService _gameService;
        public GamesController(IGameService gameService)
        {

            _gameService = gameService;
        }

        // GET all games
        [HttpGet]
        public async Task<IActionResult> GetAllGames()
        {
            List<GamesModel.Response> response = await _gameService.GetAllGamesAsync();
            return Ok(response);
        }

        // GET game by Id
        [HttpGet("{id}")]
        public async Task<IActionResult> GetGameById(int id)
        {
            try
            {
                GamesModel.Response response = await _gameService.GetGameByIdAsync(id);
                return Ok(response);
            }
            catch (GameShopServiceException ex)
            {
                return ex.ToActionResult();
            }
        }

        // POST create game
        [HttpPost]
        public async Task<IActionResult> CreateGame(GamesModel.CreateRequest createRequest)
        {
            try {
                var response = await _gameService.CreateGameAsync(createRequest);
                return Ok(response);
            }

            catch (GameShopServiceException ex)
            {
                return ex.ToActionResult();
            }
        }

        // PATCH update game
        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateGame(int id, GamesModel.UpdateRequest updateRequest)
        {
            try
            {
                var response = await _gameService.UpdateGameAsync(id, updateRequest);
                return Ok(response);
            }
            catch (GameShopServiceException ex)
            {
                return ex.ToActionResult();
            }
        }

        // DELETE game (default soft delete)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGame(int id, [FromQuery] bool isHardDelete = false)
        {
            try {
                await _gameService.DeleteGameAsync(id, isHardDelete);
                return Ok("Successfully deleted");
            }
            catch (GameShopServiceException ex)
            {
                return ex.ToActionResult();
            }
        }
    }
}
