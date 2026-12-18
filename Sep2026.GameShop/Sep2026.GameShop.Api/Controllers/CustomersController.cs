using Microsoft.AspNetCore.Mvc;
using Sep2026.GameShop.Domain;
using Sep2026.GameShop.Domain.Features.CustomerFeature;
using Sep2026.GameShop.Domain.Models;

namespace Sep2026.GameShop.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _customerService;

    public CustomersController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllCustomers()
    {
        var customers = await _customerService.GetAllCustomersAsync();
        return Ok(customers);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetCustomerById(int id)
    {
        try
        {
            var customer = await _customerService.GetCustomerByIdAsync(id);
            return Ok(customer);
        }
        catch (GameShopServiceException ex)
        {
            return ex.ToActionResult();
        }
    }

    [HttpGet("{id}/bookings")]
    public async Task<IActionResult> GetCustomerBookings(int id)
    {
        try
        {
            var bookings = await _customerService.GetCustomerBookingsAsync(id);
            return Ok(bookings);
        }
        catch (GameShopServiceException ex)
        {
            return ex.ToActionResult();
        }
    }

    [HttpGet("{id}/bookings/{bookingId}")]
    public async Task<IActionResult> GetCustomerBookingById(int id, int bookingId)
    {
        try
        {
            var booking = await _customerService.GetCustomerBookingByIdAsync(id, bookingId);
            return Ok(booking);
        }
        catch (GameShopServiceException ex)
        {
            return ex.ToActionResult();
        }
    }

    [HttpGet("{id}/gamesessions")]
    public async Task<IActionResult> GetCustomerGameSessions(int id)
    {
        try
        {
            var sessions = await _customerService.GetCustomerGameSessionsAsync(id);
            return Ok(sessions);
        }
        catch (GameShopServiceException ex)
        {
            return ex.ToActionResult();
        }
    }

    [HttpGet("{id}/gamesessions/{gameSessionId}")]
    public async Task<IActionResult> GetCustomerGameSessionById(int id, int gameSessionId)
    {
        try
        {
            var session = await _customerService.GetCustomerGameSessionByIdAsync(id, gameSessionId);
            return Ok(session);
        }
        catch (GameShopServiceException ex)
        {
            return ex.ToActionResult();
        }
    }

    [HttpPost]
    public async Task<IActionResult> CreateCustomer(CustomerModel.CreateRequest createRequest)
    {
        try
        {
            var response = await _customerService.CreateCustomerAsync(createRequest);
            return Ok(response);
        }
        catch (GameShopServiceException ex)
        {
            return ex.ToActionResult();
        }
    }

    [HttpPatch("{id}")]
    public async Task<IActionResult> UpdateCustomer(int id, CustomerModel.UpdateRequest updateRequest)
    {
        try
        {
            var response = await _customerService.UpdateCustomerAsync(id, updateRequest);
            return Ok(response);
        }
        catch (GameShopServiceException ex)
        {
            return ex.ToActionResult();
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCustomer(int id, [FromQuery] bool isHardDelete = false)
    {
        try
        {
            await _customerService.DeleteCustomerAsync(id, isHardDelete);
            return Ok("Successfully deleted");
        }
        catch (GameShopServiceException ex)
        {
            return ex.ToActionResult();
        }
    }
}
