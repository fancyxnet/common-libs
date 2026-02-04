namespace Cracker.IdentityServer.Abstractions
{
    public class UserManager
    {
        private static AsyncLocal<long> asyncLocal = null!;

        public static long? Current
        {
            get => asyncLocal?.Value;
        }

        public static void SetCurrent(long userId)
        {
            asyncLocal ??= new AsyncLocal<long>();
            asyncLocal.Value = userId;
        }
    }
}