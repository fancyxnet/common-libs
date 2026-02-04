using A.Demo.Service;
using Cracker.AspNetCore.AutoInject;
using Cracker.AspNetCore.Context;

namespace A.Demo
{
    public class DemoModule : ModuleBase
    {
        public override void Configure(ApplicationInitializationContext context)
        {

        }

        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            context.Services.AddScoped<IUserService, UserService>();
        }
    }
}
