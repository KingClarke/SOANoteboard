namespace SOANoteboard.Interfaces
{
    public interface ITokenService
    {
        string CreateToken(int userId, string email, string displayName);
    }
}