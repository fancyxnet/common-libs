using Microsoft.AspNetCore.Builder;

namespace Cracker.AspNetCore.Context;

public class ApplicationInitializationContext
{
    internal ApplicationInitializationContext(WebApplication webApplication)
    {
        Application = webApplication;
    }

    public WebApplication Application { get; }
}