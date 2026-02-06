using Cracker.AspNetCore.Interfaces;

namespace A.Demo.Service
{
    public class UserService : IUserService, IScopedDependency
    {
        public Task<string> GetUserNameAsync(long id)
        {
            if (id == 0)
            {
                throw new ArgumentException();
            }
            return Task.FromResult("cracker");
        }
    }
}
