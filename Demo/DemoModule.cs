using Cracker.AspNetCore.AutoInject;
using Cracker.AspNetCore.Context;
using Cracker.EfCore;

namespace A.Demo
{
    public class DemoModule : ModuleBase
    {
        public override void Configure(ApplicationInitializationContext context)
        {

        }

        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            context.Services.AddEfCore<DemoDbContext>(options =>
            {
                options.ConnectionString = context.Configuration.GetConnectionString("Default")!;
            });
        }
    }
}
