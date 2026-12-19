
using Microsoft.EntityFrameworkCore;
using Sep2026.SwanHtetSoe.WalletShop.Database.Models;

namespace Sep2026.WalletShop.Features.UserFeature
{
    public class UserService : IUserService
    {
        private readonly WalletShopDbContext _db;

        public UserService(WalletShopDbContext db)
        {
            _db = db;
        }

        #region GetAllUsers
        public async Task<List<UserDto>> GetAllUsers()
        {
            return await _db.Users
                .OrderBy(u => u.UserId)
                .Select(u => MapToDto(u))
                .ToListAsync();
        }
        #endregion

        #region EmailExists
        public async Task<bool> EmailExists(string email)
            => await _db.Users.AnyAsync(u => u.Email == email);
        #endregion

        #region Register
        public async Task<UserDto> Register(UserRegisterDto dto)
        {
            int newId = await _db.Users.AnyAsync()
                ? await _db.Users.MaxAsync(u => u.UserId) + 1
                : 1;
            string userCode = $"USR-{newId:D4}";

            User user = new User
            {
                UserCode     = userCode,
                FullName     = dto.FullName,
                Mobile       = dto.Mobile,
                Email        = dto.Email,
                PasswordHash = dto.Password,
                IsAdmin      = false
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            return MapToDto(user);
        }
        #endregion

        #region GetById
        public async Task<UserDto?> GetById(int userId)
        {
            return await _db.Users
                .Where(u => u.UserId == userId)
                .Select(u => new UserDto
                {
                    UserId   = u.UserId,
                    UserCode = u.UserCode,
                    FullName = u.FullName,
                    Mobile   = u.Mobile,
                    Email    = u.Email,
                    IsAdmin  = u.IsAdmin
                })
                .FirstOrDefaultAsync();
        }
        #endregion

        #region GetByUserCode
        public async Task<UserDto?> GetByUserCode(string userCode)
        {
            return await _db.Users
                .Where(u => u.UserCode == userCode)
                .Select(u => new UserDto
                {
                    UserId   = u.UserId,
                    UserCode = u.UserCode,
                    FullName = u.FullName,
                    Mobile   = u.Mobile,
                    Email    = u.Email,
                    IsAdmin  = u.IsAdmin
                })
                .FirstOrDefaultAsync();
        }
        #endregion

        // ── private helper ────────────────────────────────────────────────────
        private static UserDto MapToDto(User u) => new UserDto
        {
            UserId   = u.UserId,
            UserCode = u.UserCode,
            FullName = u.FullName,
            Mobile   = u.Mobile,
            Email    = u.Email,
            IsAdmin  = u.IsAdmin
        };
    }
}
