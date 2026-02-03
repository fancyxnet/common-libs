namespace Demo.Service
{
    public interface IUserService
    {
        Task<string> GetUserNameAsync(long id);
    }
}
