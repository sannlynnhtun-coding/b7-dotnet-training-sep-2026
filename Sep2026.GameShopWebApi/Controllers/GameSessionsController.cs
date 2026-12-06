using Sep2026.GameShopWebApi.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sep2026.GameShopWebApi.Domain.Models;
using Sep2026.GameShopWebApi.Utils;
using Sep2026.GameShopWebApi.Database.GameShopAppDbContext;
using Sep2026.GameShopWebApi.Domain.Features.GameSessionFeature;

namespace Sep2026.GameShopWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GameSessionsController : ControllerBase
    {
        private readonly IGameSessionService _gameSessionService;
        public GameSessionsController(IGameSessionService gameSessionService)
        {
            _gameSessionService = gameSessionService;
        }
        [HttpGet]
        public async Task<IActionResult> GetGameSessions()
        {
            var gameSessions = await _gameSessionService.GetAllGameSessionsAsync();
            return Ok(gameSessions);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetGameSessionById(int id)
        {
            try
            {
                var gameSession = await _gameSessionService.GetGameSessionByIdAsync(id);
                return Ok(gameSession);
            }
            catch (GameShopServiceException ex)
            {
                return ex.ToActionResult();
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateGameSession(GameSessionModel.CreateRequest createRequest)
        {
            try
            {
                var gameSession = await _gameSessionService.CreateGameSessionAsync(createRequest);
                return Ok(gameSession);

            }
            catch (GameShopServiceException ex)
            {
                return ex.ToActionResult();
            }
        }
        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateGameSession(int id, GameSessionModel.UpdateRequest updateRequest)
        {
            try
            {
                var gameSession = await _gameSessionService.UpdateGameSessionAsync(id, updateRequest);
                return Ok(gameSession);
            }
            catch (GameShopServiceException ex)
            {
                return ex.ToActionResult();
            }
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGameSession(int id, [FromQuery] bool isHardDelete = false)
        {
            try
            {
                await _gameSessionService.DeleteGameSessionAsync(id, isHardDelete);
                return Ok("Successfully deleted");

            }
            catch (GameShopServiceException ex)
            {
                return ex.ToActionResult();

            }
        }
    }
}
