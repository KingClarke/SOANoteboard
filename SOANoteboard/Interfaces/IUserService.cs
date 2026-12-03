using SOANoteboard.Dtos;

namespace SOANoteboard.Interfaces
{
    public interface IUserService
    {
        Task<IReadOnlyList<UserReadDto>> ListAsync(CancellationToken ct = default);
        Task<UserReadDto> FindAsync(int id, CancellationToken ct = default);
        Task<UserReadDto?> VerifyCredentialsAsync(string email, string password, CancellationToken ct = default);
        Task<UserReadDto> CreateAsync(CreateUserDto dto, CancellationToken ct = default);
        Task<UserReadDto> UpdateAsync(int id, UpdateUserDto dto, CancellationToken ct = default);
        Task DeleteAsync(int id, CancellationToken ct = default);
    }
}