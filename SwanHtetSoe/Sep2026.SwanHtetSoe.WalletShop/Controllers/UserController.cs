using Microsoft.AspNetCore.Mvc;
using Sep2026.SwanHtetSoe.WalletShop.Models.RequestModels;
using Sep2026.WalletShop.Domain.Models.User;
using Sep2026.WalletShop.Features.UserFeature;

namespace Sep2026.SwanHtetSoe.WalletShop.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    public async Task<IActionResult> GetUsers()
    {
        List<UserDto> users = await _userService.GetAllUsers();
        return Ok(users);
    }

    [HttpGet("Edit/{id}")]
    public async Task<IActionResult> GetUser(int id)
    {
        UserDto? user = await _userService.GetById(id);
        if (user == null)
            return NotFound();

        return Ok(user);
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] UserRegisterRequestModel requestModel)
    {
        if (await _userService.EmailExists(requestModel.Email))
            return BadRequest("Email already exists.");

        UserRegisterDto dto = new UserRegisterDto
        {
            FullName = requestModel.FullName,
            Mobile   = requestModel.Mobile,
            Email    = requestModel.Email,
            Password = requestModel.Password
        };

        UserDto newUser = await _userService.Register(dto);
        return Ok(newUser);
    }
}
