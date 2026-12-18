using Sep2026.GameShop.Domain.Models;
using Sep2026.GameShop.Database.GameShopAppDbContext;
using Sep2026.GameShop.Domain.Shared.PointSystemClient.Models;
using System.Text.Json;

namespace Sep2026.GameShop.Domain.Utils
{
    public static class ModelConverter
    {
        public static GameConsoleModel.Response ToGameConsoleResponse(GameConsole gameConsole)
        {
            return new GameConsoleModel.Response { 
                Id = gameConsole.Id,
                ConsoleNumber = gameConsole.ConsoleNumber,
                CategoryId = gameConsole.CategoryId,
                CurrentStatus = gameConsole.CurrentStatus,
                IsDeleted = gameConsole.IsDeleted,
            };
        }

        public static ConsoleCategoryModel.Response ToConsoleCategoryResponse(ConsoleCategory category)
        {
            return new ConsoleCategoryModel.Response
            {
                Id = category.Id,
                Name = category.Name,
                HourlyPrice = category.HourlyRate,
                IsDeleted = category.IsDeleted,
            };
        }

        public static GamesModel.Response ToGameResponse(Game game)
        {
            return new GamesModel.Response
            {
                Id = game.Id,
                Title = game.Title,
                CategoryId = game.CategoryId,
                TotalStock = game.TotalStock,
                AvailableStock = game.AvailableStock,
                IsDeleted = game.IsDeleted,
            };
        }

        public static CustomerModel.Response ToCustomerResponse(Customer customer)
        {
            return new CustomerModel.Response
            {
                Id = customer.Id,
                CustomerName = customer.CustomerName,
                CustomerPhoneNumber = customer.CustomerPhoneNumber,
                CustomerEmail = customer.CustomerEmail,
                IsDeleted = customer.IsDeleted,
            };
        }
        public static CustomerModel.BookingListResponse ToCustomerBookingListResponse(Customer customer ,List<Booking> bookingList)
        {
            List<BookingModel.Response> bookingResponse = bookingList.Select(ToBookingResponse).ToList();
            return new CustomerModel.BookingListResponse
            {
                Id = customer.Id,
                CustomerName = customer.CustomerName,
                CustomerPhoneNumber = customer.CustomerPhoneNumber,
                CustomerEmail = customer.CustomerEmail,
                IsDeleted = customer.IsDeleted,
                bookingList = bookingResponse
            };
        }
        public static CustomerModel.GameSessionListResponse ToCustomerGameSessionListResponse(Customer customer,List<GameSession> sessionList)
        {
            List<GameSessionModel.Response> gameSessions = sessionList.Select(ToGameSessionResponse).ToList();
            return new CustomerModel.GameSessionListResponse
            {
                Id = customer.Id,
                CustomerName = customer.CustomerName,
                CustomerPhoneNumber = customer.CustomerPhoneNumber,
                CustomerEmail = customer.CustomerEmail,
                IsDeleted = customer.IsDeleted,
                gameSessionList = gameSessions
            };

        }

        public static BookingModel.Response ToBookingResponse(Booking booking)
        {
            return new BookingModel.Response
            {
                Id = booking.Id,
                ConsoleId = booking.ConsoleId,
                CustomerId = booking.CustomerId,
                StartTime = booking.StartTime,
                EndTime = booking.EndTime,
                TotalHours = booking.TotalHours,
                TotalAmount = booking.TotalAmount,
                DepositAmount = booking.DepositAmount,
                BookingStatus = booking.BookingStatus,
                CreatedAt = booking.CreatedAt,
                UpdatedAt = booking.UpdatedAt,
                IsDeleted = booking.IsDeleted,
            };
        }

        public static GameSessionModel.Response ToGameSessionResponse(GameSession session)
        {
            return new GameSessionModel.Response
            {
                Id = session.Id,
                BookingId = session.BookingId,
                CustomerId = session.CustomerId,
                ConsoleId = session.ConsoleId,
                GameId = session.GameId,
                StartTime = session.StartTime,
                EndTime = session.EndTime,
                TotalHours = session.TotalHours,
                TotalAmount = session.TotalAmount,
                PaidAmount = session.PaidAmount,
                CreatedAt = session.CreatedAt,
                UpdatedAt = session.UpdatedAt,
                IsActive = session.IsActive,
                IsDeleted = session.IsDeleted,
            };
        }
        public static PointSystemModel.ClaimRewardRequest ToClaimRewardRequest(PointSystemModel.CustomClaimRewardRequest request)
        {
            return new PointSystemModel.ClaimRewardRequest
            {
                ExternalUserId = $"customer-{request.CustomerId}",
                RewardId = request.RewardId,
                ReferenceId = Guid.NewGuid().ToString(),
            };
        }
        

        //Custom json to dto and dto to json with naming rules
        public static T ToObjectResponse<T>(string json)
        {
            var option = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
            };

            var obj = JsonSerializer.Deserialize<T>(json,option)!;
            return obj;
        }

        public static string ToJsonString<T>(T obj)
        {
            var option = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
            string json = JsonSerializer.Serialize(obj,option);
            return json;
        }

    }
}
