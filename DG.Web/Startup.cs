using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(DG.Web.Startup))]
namespace DG.Web
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
