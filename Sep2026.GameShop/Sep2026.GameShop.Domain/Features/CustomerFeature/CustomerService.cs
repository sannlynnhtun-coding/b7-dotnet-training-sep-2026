using Microsoft.EntityFrameworkCore;
using Sep2026.GameShop.Database.GameShopAppDbContext;
using Sep2026.GameShop.Domain.Features.BookingFeature;
using Sep2026.GameShop.Domain.Models;
using Sep2026.GameShop.Domain.Utils;

namespace Sep2026.GameShop.Domain.Features.CustomerFeature;

public class CustomerService : ICustomerService
{
    private readonly GameShopAppDbContext _db;
    

    public CustomerService(GameShopAppDbContext gameShopAppDbContext)
    {
        _db = gameShopAppDbContext;
    }

    public async Task<List<CustomerModel.Response>> GetAllCustomersAsync()
    {
        var customers = await _db.Customers
            .Where(c => !c.IsDeleted)
            .ToListAsync();

        return customers.Select(ModelConverter.ToCustomerResponse).ToList();
    }

    public async Task<CustomerModel.Response> GetCustomerByIdAsync(int id)
    {
        var customer = await _db.Customers.FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);
        if (customer == null)
            throw new GameShopServiceException($"User with Id {id} is not found", GameShopFailure.NotFound);

        return ModelConverter.ToCustomerResponse(customer);
    }
    #region Customer booking and game session get methods
    public async Task<CustomerModel.BookingListResponse> GetCustomerBookingsAsync(int customerId)
    {
        //check valid id
        if (customerId <= 0)
            throw new GameShopServiceException("Invalid customer Id",GameShopFailure.InvalidRequest);
        
        //check customer actually exist
        var targetCustomer = await _db.Customers.FirstOrDefaultAsync(customer => customer.Id == customerId && !customer.IsDeleted);
        if (targetCustomer == null)
            throw new GameShopServiceException($"Customer with Id {customerId} is not found", GameShopFailure.NotFound);
        // get bookings
        List<Booking> bookingList = await _db.Bookings.Where(b => !b.IsDeleted && b.CustomerId == customerId).ToListAsync();
        
        return ModelConverter.ToCustomerBookingListResponse(targetCustomer,bookingList);
    }

    public async Task<CustomerModel.BookingListResponse> GetCustomerBookingByIdAsync(int customerId, int bookingId)
    {
        if (customerId <= 0)
            throw new GameShopServiceException("Invalid customer Id", GameShopFailure.InvalidRequest);
        if (bookingId <= 0)
            throw new GameShopServiceException("Invalid booking Id", GameShopFailure.InvalidRequest);

        var targetCustomer = await _db.Customers.FirstOrDefaultAsync(c => c.Id == customerId && !c.IsDeleted);
        if (targetCustomer == null)
            throw new GameShopServiceException($"Customer with Id {customerId} is not found", GameShopFailure.NotFound);

        var booking = await _db.Bookings.FirstOrDefaultAsync(b => b.Id == bookingId && b.CustomerId == customerId && !b.IsDeleted);
        if (booking == null)
            throw new GameShopServiceException($"Booking with Id {bookingId} is not found for customer {customerId}", GameShopFailure.NotFound);

        return ModelConverter.ToCustomerBookingListResponse(targetCustomer, [booking]);
    }

    public async Task<CustomerModel.GameSessionListResponse> GetCustomerGameSessionsAsync(int customerId)
    {
        //check valid id
        if (customerId <= 0)
            throw new GameShopServiceException("Invalid customer Id", GameShopFailure.InvalidRequest);

        //check customer actually exist
        var targetCustomer = await _db.Customers.FirstOrDefaultAsync(customer => customer.Id == customerId && !customer.IsDeleted);
        if (targetCustomer == null)
            throw new GameShopServiceException($"Customer with Id {customerId} is not found", GameShopFailure.NotFound);
        // get sessions
        List<GameSession> gameSessionList = await _db.GameSessions.Where(b => !b.IsDeleted && b.CustomerId == customerId).ToListAsync();

        return ModelConverter.ToCustomerGameSessionListResponse(targetCustomer, gameSessionList);
    }

    public async Task<CustomerModel.GameSessionListResponse> GetCustomerGameSessionByIdAsync(int customerId, int gameSessionId)
    {
        if (customerId <= 0)
            throw new GameShopServiceException("Invalid customer Id", GameShopFailure.InvalidRequest);
        if (gameSessionId <= 0)
            throw new GameShopServiceException("Invalid game session Id", GameShopFailure.InvalidRequest);

        var targetCustomer = await _db.Customers.FirstOrDefaultAsync(c => c.Id == customerId && !c.IsDeleted);
        if (targetCustomer == null)
            throw new GameShopServiceException($"Customer with Id {customerId} is not found", GameShopFailure.NotFound);

        var session = await _db.GameSessions.FirstOrDefaultAsync(s => s.Id == gameSessionId && s.CustomerId == customerId && !s.IsDeleted);
        if (session == null)
            throw new GameShopServiceException($"Game session with Id {gameSessionId} is not found for customer {customerId}", GameShopFailure.NotFound);

        return ModelConverter.ToCustomerGameSessionListResponse(targetCustomer, [session]);
    }
    #endregion

    public async Task<CustomerModel.Response> CreateCustomerAsync(CustomerModel.CreateRequest createRequest)
    {
        if (createRequest == null)
            throw new GameShopServiceException("Must define a body",GameShopFailure.InvalidRequest);

        var newCustomer = new Customer
        {
            CustomerName = string.IsNullOrWhiteSpace(createRequest.CustomerName) ? null : createRequest.CustomerName.Trim(),
            CustomerPhoneNumber = string.IsNullOrWhiteSpace(createRequest.CustomerPhoneNumber) ? null : createRequest.CustomerPhoneNumber.Trim(),
            CustomerEmail = string.IsNullOrWhiteSpace(createRequest.CustomerEmail) ? null : createRequest.CustomerEmail.Trim(),
            IsDeleted = false,
        };

        _db.Customers.Add(newCustomer);
        int status = await _db.SaveChangesAsync();
        if (status <= 0)
            throw new GameShopServiceException("Fail to create new customer" , GameShopFailure.InvalidRequest);

        return ModelConverter.ToCustomerResponse(newCustomer);
    }

    public async Task<CustomerModel.Response> UpdateCustomerAsync(int id, CustomerModel.UpdateRequest updateRequest)
    {
        if (updateRequest == null)
            throw new GameShopServiceException("Must define a body" , GameShopFailure.InvalidRequest);

        var targetCustomer = await _db.Customers.FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);
        if (targetCustomer == null)
            throw new GameShopServiceException("Customer with this Id doesn't exist", GameShopFailure.NotFound);

        if (updateRequest.CustomerName != null)
            targetCustomer.CustomerName = string.IsNullOrWhiteSpace(updateRequest.CustomerName) ? null : updateRequest.CustomerName.Trim();

        if (updateRequest.CustomerPhoneNumber != null)
            targetCustomer.CustomerPhoneNumber = string.IsNullOrWhiteSpace(updateRequest.CustomerPhoneNumber) ? null : updateRequest.CustomerPhoneNumber.Trim();

        if (updateRequest.CustomerEmail != null)
            targetCustomer.CustomerEmail = string.IsNullOrWhiteSpace(updateRequest.CustomerEmail) ? null : updateRequest.CustomerEmail.Trim();

        int status = await _db.SaveChangesAsync();
        if (status <= 0)
            throw new GameShopServiceException("Fail to update.",GameShopFailure.InvalidRequest);

        return ModelConverter.ToCustomerResponse(targetCustomer);
    }

    public async Task<bool> DeleteCustomerAsync(int id, bool isHardDelete = false)
    {
        var targetCustomer = await _db.Customers.FirstOrDefaultAsync(c => c.Id == id);
        if (targetCustomer == null)
            throw new GameShopServiceException("Customer with this Id doesn't exist", GameShopFailure.NotFound);

        bool hasBookings = await _db.Bookings.AnyAsync(b =>
            b.CustomerId == targetCustomer.Id && (isHardDelete || !b.IsDeleted));
        bool hasSessions = await _db.GameSessions.AnyAsync(s =>
            s.CustomerId == targetCustomer.Id && (isHardDelete || !s.IsDeleted));

        if (hasBookings || hasSessions)
            throw new GameShopServiceException("Customer has bookings or game sessions. Remove them first.", GameShopFailure.Conflict);

        if (isHardDelete)
            _db.Customers.Remove(targetCustomer);
        else
            targetCustomer.IsDeleted = true;

        int status = await _db.SaveChangesAsync();
        if (status <= 0)
            throw new GameShopServiceException("Fail to delete",GameShopFailure.InvalidRequest);

        return true;
    }
}
