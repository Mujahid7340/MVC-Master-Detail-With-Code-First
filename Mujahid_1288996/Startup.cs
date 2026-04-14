using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(Mujahid_1288996.Startup))]
namespace Mujahid_1288996
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
