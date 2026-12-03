using Microsoft.AspNetCore.Identity;
using SOANoteboard.Dtos;
using SOANoteboard.Exceptions;
using SOANoteboard.Interfaces;
using SOANoteboard.Models;

namespace SOANoteboard.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _users;
        private readonly PasswordHasher<User> _hasher = new();

        public UserService(IUserRepository users) => _users = users;

        public async Task<IReadOnlyList<UserReadDto>> ListAsync(CancellationToken ct = default)
        {
            var users = await _users.ListAsync(ct);
            return users.Select(ToReadDto).ToList();
        }

        public async Task<UserReadDto> FindAsync(int id, CancellationToken ct = default)
        {
            var user = await _users.FindAsync(id, ct)
                ?? throw new NotFoundException($"User {id} was not found.");

            return ToReadDto(user);
        }

        public async Task<UserReadDto> CreateAsync(CreateUserDto dto, CancellationToken ct = default)
        {
            var email = dto.Email.Trim().ToLower();

            if (await _users.EmailExistsAsync(email, null, ct))
                throw new ConflictException($"An account for '{email}' already exists.");

            var user = new User
            {
                Email = email,
                DisplayName = dto.DisplayName.Trim(),
                CreatedAt = DateTimeOffset.UtcNow
            };

            // Only store the Hash
            user.PasswordHash = _hasher.HashPassword(user, dto.Password);

            await _users.AddAsync(user, ct);
            return ToReadDto(user);
        }

        public async Task<UserReadDto> UpdateAsync(int id, UpdateUserDto dto, CancellationToken ct = default)
        {
            var user = await _users.FindAsync(id, ct)
                ?? throw new NotFoundException($"User {id} was not found.");

            user.DisplayName = dto.DisplayName.Trim();

            await _users.UpdateAsync(user, ct);
            return ToReadDto(user);
        }

        public async Task DeleteAsync(int id, CancellationToken ct = default)
        {
            var user = await _users.FindAsync(id, ct)
                ?? throw new NotFoundException($"User {id} was not found.");

            // Cascades: deleting a user deletes their projects
            await _users.DeleteAsync(user, ct);
        }

        public async Task<UserReadDto?> VerifyCredentialsAsync(string email, string password, CancellationToken ct = default)
        {
            var user = await _users.FindByEmailAsync(email, ct);

            if (user is null)
                return null;

            var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, password);

            if (result == PasswordVerificationResult.Failed)
                return null;

            return ToReadDto(user);
        }

        private static UserReadDto ToReadDto(User u) =>
            new(u.Id, u.Email, u.DisplayName, u.CreatedAt, u.Projects.Count);
    }
}