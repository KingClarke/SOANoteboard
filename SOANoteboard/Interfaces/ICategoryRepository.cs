namespace SOANoteboard.Interfaces
{
    public interface ICategoryRepository
    {
        Task<bool> ExistsAsync(int id, CancellationToken ct = default);
    }
}