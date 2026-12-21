using System;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNet.Identity;
using SyncSphere.Data;
using SyncSphere.Models;
using SyncSphere.Models.Auth;

namespace SyncSphere.Services
{
    public static class AuthenticationService
    {
        private static readonly PasswordHasher PasswordHasher = new PasswordHasher();
        private static readonly string DummyPasswordHash = PasswordHasher.HashPassword(Guid.NewGuid().ToString("N"));

        public static async Task<UserResponseDto> RegisterAsync(RegisterRequestDto request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Email))
            {
                throw new ArgumentException("A registration email is required.", nameof(request));
            }

            var normalizedEmail = NormalizeEmail(request.Email);

            using (var context = new ApplicationDbContext())
            {
                if (await context.Users.AnyAsync(candidate => candidate.Email == normalizedEmail))
                {
                    return null;
                }

                var employeeRole = await context.Roles.SingleOrDefaultAsync(role => role.RoleName == "Employee");
                if (employeeRole == null)
                {
                    throw new InvalidOperationException("The Employee role has not been provisioned.");
                }

                var user = new User
                {
                    FullName = request.FullName.Trim(),
                    Email = normalizedEmail,
                    PasswordHash = PasswordHasher.HashPassword(request.Password),
                    RoleId = employeeRole.RoleId,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                context.Users.Add(user);
                try
                {
                    await context.SaveChangesAsync();
                }
                catch (DbUpdateException exception)
                {
                    if (IsUniqueConstraintViolation(exception))
                    {
                        return null;
                    }

                    throw;
                }

                user.Role = employeeRole;
                return ToResponse(user);
            }
        }

        public static async Task<User> ValidateCredentialsAsync(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(password) || password.Length > 128)
            {
                PasswordHasher.VerifyHashedPassword(DummyPasswordHash, password ?? string.Empty);
                return null;
            }

            var normalizedEmail = NormalizeEmail(email);

            using (var context = new ApplicationDbContext())
            {
                var user = await context.Users
                    .Include(item => item.Role)
                    .SingleOrDefaultAsync(item => item.Email == normalizedEmail);

                var passwordHash = user == null ? DummyPasswordHash : user.PasswordHash;
                var verification = PasswordHasher.VerifyHashedPassword(passwordHash, password);

                if (user == null || !user.IsActive || verification == PasswordVerificationResult.Failed)
                {
                    return null;
                }

                if (verification == PasswordVerificationResult.SuccessRehashNeeded)
                {
                    user.PasswordHash = PasswordHasher.HashPassword(password);
                    user.UpdatedAt = DateTime.UtcNow;
                    await context.SaveChangesAsync();
                }

                return user;
            }
        }

        public static async Task<UserResponseDto> GetUserResponseAsync(int userId)
        {
            using (var context = new ApplicationDbContext())
            {
                var user = await context.Users
                    .Include(item => item.Role)
                    .SingleOrDefaultAsync(item => item.UserId == userId && item.IsActive);

                return user == null ? null : ToResponse(user);
            }
        }

        public static async Task<PasswordChangeResult> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
        {
            using (var context = new ApplicationDbContext())
            {
                var user = await context.Users.SingleOrDefaultAsync(item => item.UserId == userId);
                if (user == null || !user.IsActive)
                {
                    return PasswordChangeResult.UserUnavailable;
                }

                var verification = PasswordHasher.VerifyHashedPassword(user.PasswordHash, currentPassword);
                if (verification == PasswordVerificationResult.Failed)
                {
                    return PasswordChangeResult.InvalidCurrentPassword;
                }

                user.PasswordHash = PasswordHasher.HashPassword(newPassword);
                user.UpdatedAt = DateTime.UtcNow;
                await context.SaveChangesAsync();
                return PasswordChangeResult.Success;
            }
        }

        public static async Task RevokeTokenAsync(string tokenHash, DateTime expiresAtUtc)
        {
            using (var context = new ApplicationDbContext())
            {
                if (await context.RevokedAccessTokens.AnyAsync(token => token.TokenHash == tokenHash))
                {
                    return;
                }

                var expiredTokens = await context.RevokedAccessTokens
                    .Where(token => token.ExpiresAtUtc <= DateTime.UtcNow)
                    .ToListAsync();
                context.RevokedAccessTokens.RemoveRange(expiredTokens);
                context.RevokedAccessTokens.Add(new RevokedAccessToken
                {
                    TokenHash = tokenHash,
                    ExpiresAtUtc = expiresAtUtc
                });

                try
                {
                    await context.SaveChangesAsync();
                }
                catch (DbUpdateException exception)
                {
                    if (!IsUniqueConstraintViolation(exception))
                    {
                        throw;
                    }
                }
            }
        }

        public static ClaimsIdentity CreateClaimsIdentity(User user, string authenticationType)
        {
            var identity = new ClaimsIdentity(authenticationType, ClaimTypes.Name, ClaimTypes.Role);
            identity.AddClaim(new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()));
            identity.AddClaim(new Claim(ClaimTypes.Name, user.FullName));
            identity.AddClaim(new Claim(ClaimTypes.Email, user.Email));
            identity.AddClaim(new Claim(ClaimTypes.Role, user.Role.RoleName));
            return identity;
        }

        private static UserResponseDto ToResponse(User user)
        {
            return new UserResponseDto
            {
                UserId = user.UserId,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role.RoleName,
                ProfileImage = user.ProfileImage,
                CreatedAt = user.CreatedAt
            };
        }

        private static string NormalizeEmail(string email)
        {
            return email.Trim().ToLowerInvariant();
        }

        private static bool IsUniqueConstraintViolation(DbUpdateException exception)
        {
            for (Exception current = exception; current != null; current = current.InnerException)
            {
                var sqlException = current as SqlException;
                if (sqlException == null)
                {
                    continue;
                }

                foreach (SqlError error in sqlException.Errors)
                {
                    if (error.Number == 2601 || error.Number == 2627)
                    {
                        return true;
                    }
                }
            }

            return false;
        }
    }

    public enum PasswordChangeResult
    {
        Success,
        InvalidCurrentPassword,
        UserUnavailable
    }
}
