using Demo.Service;
using Fancyx.Core.AutoInject;
using Fancyx.Core.Context;

namespace Demo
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
